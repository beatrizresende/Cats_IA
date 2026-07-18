using MCPServer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
var catFactApiUri = "https://catfact.ninja/";

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<CatFactTools>();

builder.Services.AddHttpClient<CatFactService>(client =>
{
    client.BaseAddress = new Uri(catFactApiUri);
});

await builder.Build().RunAsync();
