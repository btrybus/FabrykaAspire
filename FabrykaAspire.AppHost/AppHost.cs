var builder = DistributedApplication.CreateBuilder(args);


var postgres = builder
        .AddPostgres("postgres")
        .WithPgAdmin()
        .WithLifetime(ContainerLifetime.Persistent);

var fabrykaDb = postgres.AddDatabase("fabrykadb");

var ollama = builder
    .AddOllama("ollama")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)  
    .WithOpenWebUI();

var llama = ollama.AddModel("llama3.2");
var embedding = ollama.AddModel("all-minilm");

var fabryka = builder
    .AddProject<Projects.FabrykaAPI>("fabryka")
    .WithReference(fabrykaDb)
    .WithReference(llama)
    .WithReference(embedding)
    .WaitFor(fabrykaDb)
    .WaitFor(llama)
    .WaitFor(embedding);

builder.AddProject<Projects.FabrykaAspire_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(fabryka)
    .WaitFor(fabryka);

builder.Build().Run();
