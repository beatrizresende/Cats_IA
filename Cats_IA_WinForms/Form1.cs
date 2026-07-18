using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace Cats_IA_WinForms
{
    public partial class Form1 : Form
    {
        private McpClient _mcpClient;
        private List<ChatMessage> _chatHistory;
        private IChatClient _chatClient;

        public Form1(IChatClient chatClient, List<ChatMessage> chatHistory)
        {
            InitializeComponent();
            _chatClient = chatClient;
            _chatHistory = chatHistory;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            string serverPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MCPServer", "MCPServer.exe");

            var processConfig = new StdioClientTransportOptions
            {
                Command = "dotnet",
                Args = new[] { "run", "--project", serverPath }
            };

            // 2. Inicializar o cliente MCP
            _mcpClient = new McpClient(new StdioClientTransport(processConfig));

            await _mcpClient.InitializeAsync();
        }

        private void send_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(messageTextBox.Text))
            {
                string userMessage = messageTextBox.Text;
                chat.Items.Add($"You: {userMessage}");
                _chatHistory.Add(new ChatMessage(ChatRole.User, userMessage));
                messageTextBox.Clear();
            }

            SendMessage();
        }

        private void SendMessage()
        {
            var response = _chatClient.GetResponseAsync(_chatHistory).Result;
            chat.Items.Add($"AI Response: {response}");
        }
    }

    public class StdioClientTransportOptions
    {
        public string Command { get; set; }
        public string[] Args { get; set; }
    }
}
