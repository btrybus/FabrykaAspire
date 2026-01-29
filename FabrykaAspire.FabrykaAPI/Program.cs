using FabrykaAPI;
using FabrykaAPI.Models;
using FabrykaAPI.Services;
using FabrykaModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SemanticKernel.Connectors.InMemory;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.AddNpgsqlDbContext<FabrykaDbContext>(connectionName: "fabrykadb");
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.AddKeyedOllamaApiClient(ServiceKeys.Llama).AddKeyedEmbeddingGenerator(ServiceKeys.Embedding);

builder.Services.AddSingleton<FabrykaEmbeddings>();
builder.Services.AddScoped<MaszynaAIService>();

// Add JWT configuration
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.IncludeErrorDetails = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "FabrykaIssuer",
        ValidAudience = "FabrykaAudience",
        IssuerSigningKey =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Authentication:Schemes:Bearer:Key"]))
    };
});

builder.Services.AddAuthorization();


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseMigration();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var aiService = scope.ServiceProvider.GetRequiredService<FabrykaEmbeddings>();
        var db = scope.ServiceProvider.GetRequiredService<FabrykaDbContext>();
        var embeddingGenerator = scope.ServiceProvider.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>(ServiceKeys.Embedding);
        await aiService.InitEmbeddingsAsync(embeddingGenerator, db);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to initialize embeddings: {ex.Message}");
    }
}

app.MapGet("/maszyna/", async (FabrykaDbContext db) =>
    await db.Maszyny.ToListAsync());

app.MapGet("/maszyna/{id:int}", async (int id, FabrykaDbContext db) =>
    await db.Maszyny.FindAsync(id)
        is Maszyna maszyna
        ? Results.Ok(maszyna)
        : Results.NotFound());

app.MapGet("/maszyna/search/{query}", async (string query, FabrykaDbContext db) =>
    await db.Maszyny.Where(m => m.Nazwa.Contains(query)).ToListAsync());

app.MapPost("/maszyna", async (Maszyna maszyna, FabrykaDbContext db) =>
{
    db.Maszyny.Add(maszyna);
    await db.SaveChangesAsync();

    return Results.Created($"/maszyna/{maszyna.Id}", maszyna);
});

app.MapPut("/maszyna/{id}", async (int id, Maszyna maszyna, FabrykaDbContext db) =>
{
    var maszynaWBazie = await db.Maszyny.FindAsync(id);

    if (maszynaWBazie is null)
        return Results.NotFound();

    maszynaWBazie.Nazwa = maszyna.Nazwa;
    maszynaWBazie.DataUruchomienia = maszyna.DataUruchomienia;
    maszynaWBazie.HalaId = maszyna.HalaId;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/maszyna/{id}", async (int id, FabrykaDbContext db) =>
{
    if (await db.Maszyny.FindAsync(id) is Maszyna maszyna)
    {
        db.Maszyny.Remove(maszyna);
        await db.SaveChangesAsync();
        return Results.Ok(maszyna);
    }

    return Results.NotFound();
});


app.MapPost("/security/getToken", (string username, string password) =>
{
    if (username == "admin@fabryka.com" && password == "P@ssword")
    {
        var token = GenerateJwtToken(username, builder.Configuration["Authentication:Schemes:Bearer:Key"]);
        return Results.Ok(new { Token = token });
    }

    return Results.Unauthorized();
});


app.MapGet("/maszynaoperator/{id}", async (int id, FabrykaDbContext db) =>
    {
        var ops = from o in db.Operatorzy
            where o.Maszyny.Any(m => m.Id == id)
            select o;
        return await ops.ToListAsync();
    })
    .RequireAuthorization();

// AI Search
app.MapGet("maszyna/aisearch/{query}", async (string query, MaszynaAIService service) =>
{
    try
    {
        var maszyny = await service.SearchMachinesAsync(query);

        var maszynyList = maszyny.Select(m => new
        {
            m.Id,
            m.Nazwa,
            m.Opis,
            m.DataUruchomienia,
            Hala = m.Hala == null ? null : new
            {
                m.Hala.Id,
                m.Hala.Nazwa
            },
        });

        return Results.Ok(maszynyList);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message);
    }
})
.WithName("AISearchMachines")
.Produces<List<Maszyna>>(StatusCodes.Status200OK);

string GenerateJwtToken(string username, string apikey)
{
    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(apikey));
    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(JwtRegisteredClaimNames.Sub, username),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

    var token = new JwtSecurityToken(
        "FabrykaIssuer",
        "FabrykaAudience",
        claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
