//using API.Services;
using StackExchange.Redis;
using API.DB;
using API.Services.Login;
using Microsoft.EntityFrameworkCore;
using JWT.Extensions.AspNetCore;
using JWT.Algorithms;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddGrpc();
var redisOptions = ConfigurationOptions.Parse(builder.Configuration["CacheConnection"]!);
builder.Services.AddStackExchangeRedisCache(option =>
{
    option.ConfigurationOptions = redisOptions;
});
builder.Services.AddDbContextPool<Context>(
    ctx => ctx.UseNpgsql(builder.Configuration.GetConnectionString("DatabaseConnection"))
        .EnableThreadSafetyChecks(true)
        .EnableDetailedErrors(true)
        .EnableServiceProviderCaching(false)
);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtAuthenticationDefaults.AuthenticationScheme;
}).AddJwt();
builder.Services.AddSingleton<IAlgorithmFactory>(new ECDSAAlgorithmFactory());

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
app.MapGrpcService<LoginService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
