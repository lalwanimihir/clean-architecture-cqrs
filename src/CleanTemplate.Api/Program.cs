using CleanTemplate.Api;
using CleanTemplate.Application;
using CleanTemplate.Infrastructure;
using FastEndpoints;
using FastEndpoints.OpenApi;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(logger => logger.ReadFrom.Configuration(builder.Configuration));
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddFastEndpoints();
builder.Services.OpenApiDocument(options =>
{
    options.DocumentName = "v1";
    options.Title = "Clean Architecture template";
    options.ShortSchemaNames = true;
});

var app = builder.Build();

app.Services.CreateDatabase();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseFastEndpoints(config =>
    // Validation errors look the same as ASP.NET Core's own: one list of messages for each field.
    config.Errors.ResponseBuilder = (failures, _, statusCode) => new HttpValidationProblemDetails(
        failures.GroupBy(f => f.PropertyName).ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray()))
    {
        Status = statusCode
    });
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Clean Architecture template"));
app.Run();

/// <summary>Exposed for WebApplicationFactory in the integration tests.</summary>
public partial class Program;
