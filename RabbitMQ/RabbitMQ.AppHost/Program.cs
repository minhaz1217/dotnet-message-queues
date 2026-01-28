var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.RabbitMQ_ApiService>("apiservice");

builder.AddProject<Projects.RabbitMQ_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService);

builder.Build().Run();
