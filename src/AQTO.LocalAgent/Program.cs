using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var configuredPort = Environment.GetEnvironmentVariable("AQTO_LOCAL_AGENT_PORT");
var port = int.TryParse(configuredPort, out var parsedPort) && parsedPort is > 0 and <= 65535
    ? parsedPort
    : 8765;

// The Local Agent is intentionally loopback-only. Do not change this to 0.0.0.0
// without a separate security review and an explicit remote-access design.
builder.WebHost.UseUrls($"http://127.0.0.1:{port}");

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "AQTO.LocalAgent",
    version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "0.0.0"
}));

app.MapGet("/api/v1/cad/status", (HttpContext context) =>
{
    var authFailure = Authorize(context);
    if (authFailure is not null)
        return authFailure;

    return Results.Ok(new
    {
        connectorState = "unavailable",
        reasonCode = "CONNECTOR_NOT_CONFIGURED",
        autoCadDetected = (bool?)null,
        activeDrawingAvailable = false,
        message = "No verified AutoCAD connector has been configured."
    });
});

app.MapGet("/api/v1/cad/capabilities", (HttpContext context) =>
{
    var authFailure = Authorize(context);
    if (authFailure is not null)
        return authFailure;

    return Results.Ok(new
    {
        apiVersion = "v1",
        capabilities = Array.Empty<object>(),
        note = "Capabilities are advertised only after their connector implementation and tests are verified."
    });
});

app.Run();

static IResult? Authorize(HttpContext context)
{
    var expected = Environment.GetEnvironmentVariable("AQTO_LOCAL_AGENT_TOKEN");
    if (string.IsNullOrWhiteSpace(expected))
    {
        return Results.Problem(
            title: "Local Agent is not configured",
            detail: "Set AQTO_LOCAL_AGENT_TOKEN in the local process environment.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    var header = context.Request.Headers.Authorization.ToString();
    const string prefix = "Bearer ";
    if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        return Results.Unauthorized();

    var supplied = header[prefix.Length..].Trim();
    var expectedBytes = Encoding.UTF8.GetBytes(expected);
    var suppliedBytes = Encoding.UTF8.GetBytes(supplied);

    return CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes)
        ? null
        : Results.Unauthorized();
}

public partial class Program { }
