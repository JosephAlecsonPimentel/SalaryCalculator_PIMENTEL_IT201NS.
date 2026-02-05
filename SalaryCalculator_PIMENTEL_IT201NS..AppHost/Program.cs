var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.SalaryCalculator_PIMENTEL_IT201NS__ApiService>("apiservice");

builder.AddProject<Projects.SalaryCalculator_PIMENTEL_IT201NS__Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
