var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.tcc>("tcc");

builder.Build().Run();
