using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis", 6379);
var postgres = builder.AddPostgres("postgresql", port: 5432);
var db = postgres.AddDatabase("novelshit");

var api = builder.AddProject<Projects.API>("api")
    .WithReference(db).WaitFor(db)
    .WithReference(redis).WaitFor(redis);
builder.AddProject<Projects.Frontend>("frontend").WithReference(api).WaitFor(api).WithReference(redis);

builder.Build().Run();
