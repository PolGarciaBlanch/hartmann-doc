using Hartmann_Doc.Interfaces;
using Hartmann_Doc.Model;
using Hartmann_Doc.Model.DTO;
using Hartmann_Doc.Services;

var builder = Host.CreateEmptyApplicationBuilder(
    new HostApplicationBuilderSettings()
);

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IEmergencyService, EmergencyService>();
builder.Services.AddSingleton<ICAPService, CAPService>();

await builder.Build().RunAsync();
