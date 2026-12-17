using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var configuredPort = Environment.GetEnvironmentVariable("AQTO_LOCAL_AGENT_PORT");
var port = int.TryParse(configuredPort, out var parsedPort) && parsedPort is > 0 and <= 65535
    ? parsedPort
    : 8765;

builder.WebHost.UseUrls($"http://127.0.0.1:{port}");

var app = builder.Build();
var knowledge = new KnowledgeIndex();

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

app.MapGet("/api/v1/knowledge/status", (HttpContext context) =>
{
    var authFailure = Authorize(context);
    if (authFailure is not null)
        return authFailure;

    var status = knowledge.GetStatus();
    return Results.Ok(status);
});

app.MapPost("/api/v1/knowledge/scan", async (HttpContext context, CancellationToken cancellationToken) =>
{
    var authFailure = Authorize(context);
    if (authFailure is not null)
        return authFailure;

    try
    {
        var result = await knowledge.ScanAsync(cancellationToken);
        return Results.Ok(result);
    }
    catch (InvalidOperationException ex)
    {
        return Results.Problem(title: "Knowledge source is not configured", detail: ex.Message,
            statusCode: StatusCodes.Status409Conflict);
    }
    catch (OperationCanceledException)
    {
        return Results.Problem(title: "Knowledge scan cancelled", statusCode: 499);
    }
});

app.MapGet("/api/v1/knowledge/search", (HttpContext context, string? q, int? limit) =>
{
    var authFailure = Authorize(context);
    if (authFailure is not null)
        return authFailure;

    if (string.IsNullOrWhiteSpace(q))
        return Results.BadRequest(new { error = "Query parameter 'q' is required." });

    return Results.Ok(knowledge.Search(q, Math.Clamp(limit ?? 10, 1, 50)));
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

    var suppliedBytes = Encoding.UTF8.GetBytes(header[prefix.Length..].Trim());
    var expectedBytes = Encoding.UTF8.GetBytes(expected);
    return suppliedBytes.Length == expectedBytes.Length &&
           CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes)
        ? null
        : Results.Unauthorized();
}

public partial class Program { }
