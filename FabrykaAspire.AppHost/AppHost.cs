var builder = DistributedApplication.CreateBuilder(args);


var postgres = builder
        .AddPostgres("postgres")
        .WithPgAdmin()
        .WithLifetime(ContainerLifetime.Persistent);

var fabrykaDb = postgres.AddDatabase("fabrykadb");

var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithOpenWebUI();

var phi3 = ollama.AddModel("phi3", "phi3");
var llama = ollama.AddModel("llama","llama3.2");
var embedding = ollama.AddModel("all-minilm", "all-minilm");


/*var ollama = builder
    .AddOllama("ollama")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithGPUSupport()
    .WithOpenWebUI();

var llama = ollama.AddModel("llama3.2");
var embedding = ollama.AddModel("all-minilm");
*/

var fabryka = builder
    .AddProject<Projects.FabrykaAPI>("fabryka")
    .WithReference(fabrykaDb)
    .WithReference(ollama)
    .WithReference(phi3)
    .WithReference(llama)
    .WithReference(embedding)
    .WaitFor(fabrykaDb)
    .WaitFor(ollama)
    .WaitFor(phi3)
    .WaitFor(llama)
    .WaitFor(embedding)
    ;

builder.AddProject<Projects.FabrykaAspire_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(fabryka)
    .WaitFor(fabryka);

builder.Build().Run();
