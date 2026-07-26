using System.Text.Json.Serialization;
using ElectroPi.TaskManager.Api.Middleware;
using ElectroPi.TaskManager.Infrastructure.Persistence;

namespace ElectroPi.TaskManager.Api.Extensions;

public static class ApiServiceRegistration
{
    public const string SpaCorsPolicy = "SpaCors";

    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Accept and emit enums as their names ("ToDo") rather than integers.
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // OpenAPI document (served at /openapi/v1.json) — rendered by Scalar in Program.cs.
        services.AddOpenApi();

        // RFC 7807 responses, produced centrally by GlobalExceptionHandler.
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        // Health check that also verifies the database is reachable.
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("database");

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:5173"];

        services.AddCors(options =>
            options.AddPolicy(SpaCorsPolicy, policy =>
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()));

        return services;
    }
}
