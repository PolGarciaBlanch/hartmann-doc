using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class EchoTool
{
    [McpServerTool, Description("Returns a hello message.")]
    public static string Hello(string name) => $"Hello {name} from MCP (.NET)!";
}