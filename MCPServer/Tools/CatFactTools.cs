using MCPServer.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>

[McpServerToolType]
internal class CatFactTools
{
    private readonly CatFactService _catFactService;

    public CatFactTools(CatFactService catFactService)
    {
        _catFactService = catFactService;
    }

    [McpServerTool]
    [Description("Gets a random fact about cats")]
    public string GetRandomFact()
    {
        return _catFactService.GetRandomFactAsync().Result?.Fact ?? string.Empty;
    }
    
    
    [McpServerTool]
    [Description("Gets a list of random facts about cats")]
    public List<string> GetListOfFacts()
    {
        Console.WriteLine("Fui chamada");
        var facts = _catFactService.GetListOfFactsAsync().Result;
        return facts?.Select(f => f?.Fact ?? string.Empty).ToList() ?? new List<string>();
    }
    
    
    [McpServerTool]
    [Description("Gets a list of cat breeds")]
    public List<string> GetListOfBreeds()
    {
        var breeds = _catFactService.GetListOfBreedsAsync().Result;
        return breeds?.Select(b => b?.Breed ?? string.Empty).ToList() ?? new List<string>();
    }
}
