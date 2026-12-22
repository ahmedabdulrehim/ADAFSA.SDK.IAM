using ADAFSA.Sdk.Auth.AspNetCore;

namespace ReferenceService;

/// <summary>Builds the reference service, so integration tests can start it on a test server.</summary>
public static class ReferenceServiceApp
{
    /// <summary>Creates the application with its endpoints.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <param name="configure">Optional changes to the builder, such as a test server or test settings.</param>
    public static WebApplication Build(string[] args, Action<WebApplicationBuilder>? configure = null)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers().AddApplicationPart(typeof(ReferenceServiceApp).Assembly);
        configure?.Invoke(builder);
        builder.Services.AddUdpAuth(builder.Configuration);

        var app = builder.Build();
        app.UseUdpAuth();
        app.MapGet("/minimal/ping", () => Results.Ok(new { source = "minimal" }));
        app.MapControllers();
        return app;
    }
}
