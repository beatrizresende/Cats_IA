**TUTORIAL**

- Download and install **Ollama**
- Run model **Llama3.2** on command line
- Clone repo
- Open solution in Visual Studio
- Launch **Console + MCP Server** Profile
- Ask random questions of questions about cats: 1. random fact; 2. list of facts; 3. list of breeds.

*How does it work?*
1. Console App receives your prompt and directs it to llama3.2, which is currently running on command line.
2. The LLM model thinks about the prompt and decides to answer by itself or using the Tools (which provide the cat facts)
3. The Tools are called through the MCP Server.
4. The called tool makes a request to Cat Fact API.
5. The server gives AI the answer.
6. The answer is shown in the Console App.

**TUTORIAL**

- Baixe e instale o **Ollama**.
- Execute o modelo **Llama 3.2** pelo terminal.
- Clone o repositório.
- Abra a solução no Visual Studio.
- Inicie o perfil **Console + MCP Server**.
- Faça perguntas aleatórias ou relacionadas a gatos, por exemplo:
  1. Um fato aleatório sobre gatos;
  2. Uma lista de fatos sobre gatos;
  3. Uma lista de raças de gatos.

*Como funciona?*
1. A aplicação Console recebe a pergunta do usuário e a envia para o modelo Llama 3.2, que está em execução por meio do Ollama.
2. O modelo de IA analisa a solicitação e decide se consegue respondê-la diretamente ou se precisa utilizar uma Tool (ferramenta) para obter informações externas.
3. Caso seja necessário, a ferramenta é chamada através do MCP Server.
4. A ferramenta realiza uma requisição para a Cat Facts API.
5. O MCP Server recebe os dados retornados pela API e os encaminha ao modelo de IA.

6. Com essas informações, o modelo gera uma resposta em linguagem natural, que é exibida na aplicação **Console**.
