using Jotanunes.API.Internal.Swagger;
using Jotanunes.API.Shared.Json;
using Jotanunes.API.Shared.Middlewares;
using Jotanunes.Infra.IoC;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddTelemetry("jotanunes-internal");

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.ApplyPendingMigrations();

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new BrazilDateTimeConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Jotanunes - Back-office (Interno)",
        Version = "v1",
        Description = "API da frente interna, usada pela equipe da Jotanunes. Sem autenticação nesta etapa."
    });

    options.ResolveConflictingActions(descriptions => descriptions.First(d =>
        d.SupportedRequestFormats.Any(f => f.MediaType == "application/json")));
    options.OperationFilter<WorkSiteCreateOperationFilter>();
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();
