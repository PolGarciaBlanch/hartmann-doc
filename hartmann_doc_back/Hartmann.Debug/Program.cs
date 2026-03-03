//using Hartmann_Doc.Model;
//using Hartmann_Doc.Model.DTO;
//using Hartmann_Doc.Services;
//using Microsoft.Extensions.Configuration;

//var configuration = new ConfigurationBuilder()
//    .AddJsonFile("appsettings.json", optional: true)
//    .AddEnvironmentVariables()
//    .Build();

//var httpClient = new HttpClient();

//var serviceCAP = new CAPService(httpClient, configuration);
//var serviceEmergency = new EmergencyService(httpClient, configuration);

////Console.WriteLine("\n=== TEST CAP ===");

////var capResponse = await serviceCAP.GetCAPInformation();
////foreach (var cap in capResponse.CAPs)
////{
////    Console.WriteLine($"{cap.CAPName} - {cap.Distance} km");
////}

//Console.WriteLine("=== TEST EMERGENCY ===");

//var emergencyResponse = await serviceEmergency.GetEmergencyInformation(
//    new EmergencyInputDTO
//    {
//        SymptomsDescription = "High fever, dry cough and fatigue for 2 days",
//        IsForMe = true,
//        Patient = new Patient
//        {
//            ID = "09101432X",
//            BirthDate = new DateTime(1985, 5, 20),
//            FullName = "John Doe",
//            Phone = "+34654351578"
//        }
//    });

//Console.WriteLine($"Score: {emergencyResponse.ScoreNumber}");
//Console.WriteLine($"Recommendation: {emergencyResponse.AIRecomendation}");

using ModelContextProtocol;
using ModelContextProtocol.Client;

var serverProject = @"C:\Users\PalmaLimaAdrian-CLA\REPOS\Hartmann Doc\Hartmann Doc\Hartmann Doc.csproj";

var clientTransport = new StdioClientTransport(new()
{
    Name = "Hartmann Server",
    Command = "dotnet",
    Arguments = ["run", "--project", serverProject, "--no-build"]
});

await using var mcpClient = await McpClientFactory.CreateAsync(clientTransport);

var tools = await mcpClient.ListToolsAsync();

Console.WriteLine("Connected tools:");
foreach (var tool in tools)
{
    Console.WriteLine($"- {tool.Name}");
}

