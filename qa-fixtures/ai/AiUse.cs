// AI usage planted on purpose: see expected-findings.json. Nothing here runs.
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Anthropic;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.SemanticKernel;
using OllamaSharp;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace Qa.Ai
{
    public class AiUse
    {
        // We compared gpt-4-turbo last year and dropped it (a comment is not usage).
        public const string PrinterModel = "LaserJet-4000";

        public ChatClient Chat() => new ChatClient("gpt-4o-mini", Environment.GetEnvironmentVariable("OPENAI_API_KEY"));

        public EmbeddingClient Embeddings() =>
            new EmbeddingClient("text-embedding-3-small", Environment.GetEnvironmentVariable("OPENAI_API_KEY"));

        public ChatClient AzureChat() => new AzureOpenAIClient(
            new Uri("https://qa-example.openai.azure.com"),
            new AzureKeyCredential(Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY"))).GetChatClient("gpt-4.1");

        public Kernel Agent() => Kernel.CreateBuilder()
            .AddOpenAIChatCompletion("gpt-4o-mini", Environment.GetEnvironmentVariable("OPENAI_API_KEY")).Build();

        public OllamaApiClient Local() => new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.1:8b");

        public object Claude() => new { model = "claude-sonnet-4-5", client = new AnthropicClient() };

        public Task<string> Direct() => new HttpClient().GetStringAsync("https://api.mistral.ai/v1/chat/completions");
    }
}
