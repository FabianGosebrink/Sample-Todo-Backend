using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoBackend.Extensions;
using TodoBackend.Hubs;
using TodoBackend.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddCustomCors("AllowAllOrigins");
builder.Services.AddRouting(config => config.LowercaseUrls = true);

builder.Services.AddDbContext<TodoDbContext>(opt => opt.UseInMemoryDatabase("TodoDb"));
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddSignalR();
builder.Services.AddMappingProfiles();
builder.Services.AddVersioning();
builder.Services.AddOpenApiDocuments("v1", "v2");

var app = builder.Build();

// OpenAPI documents are served at /openapi/{version}.json, the Scalar UI at /scalar
app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.WithTitle("Sample Todo API");
    options.AddDocument("v1", "V1", isDefault: true);
    options.AddDocument("v2", "V2");
});

app.UseCors("AllowAllOrigins");

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHub<TodoHub>("/todohub");

app.Run();
