using Microsoft.AspNetCore.DataProtection;
using PerfumeShop.Api.Extensions;
using PerfumeShop.Application.Extensions;
using PerfumeShop.Infrastructure.Extensions;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, ".keys")))
    .SetApplicationName("PerfumeShop.Api");
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientApps", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173",
                "http://localhost:5601",
                "http://127.0.0.1:5601",
                "http://localhost:5501",
                "http://127.0.0.1:5501",
                "https://localhost:7178");
    });
});

var app = builder.Build();

await app.SeedAsync();
app.UseAppPipeline();
app.Run();
