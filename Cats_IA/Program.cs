using Microsoft.Extensions.AI;
using OllamaSharp;

var ollamaUri = "http://localhost:11434";
var ollamaModel = "llama3.2";
var aiContextGuide = "You are a proactive assistant to a biologist. Use the available tools to provide facts and information about cats." +
    "Be straight and clear with your answers. Use the tools provided to enrich your answers." +
    "Available tools:" +
    "Get Random Fact: gets a random fact about cats" +
    "Get List of Facts: gets a list of random facts about cats" +
    "Get List of Breeds: gets a list of cat breeds" +
    "You can use the tools by invoking them in your responses. For example, you can say 'I will use the Get Random Fact tool to provide you " +
    "with a fact about cats.' Always use the tools when the subject is about cats. If you can't find and answer to the biologist's request, " +
    "explain so and answer it by yourself, using your own knowledge.";

IChatClient chatClient = new OllamaApiClient(ollamaUri, ollamaModel);
chatClient = chatClient.AsBuilder().UseFunctionInvocation().Build();

List<ChatMessage> chatHistory = new();
ChatMessage aiContext = new(ChatRole.System, aiContextGuide);
chatHistory.Add(aiContext);

Console.WriteLine("Welcome to the AI Chat - Learn about cats!");

while (true)
{
    Console.Write("Prompt: ");
    var prompt = Console.ReadLine();
    chatHistory.Add(new ChatMessage(ChatRole.User, prompt));

    Console.Write("AI Response:");
    var response = "";
    await foreach (ChatResponseUpdate item in
        chatClient.GetStreamingResponseAsync(chatHistory))
    {
        Console.Write(item.Text);
        response += item.Text;
    }
    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
    Console.WriteLine();
}