using System.Text;
using System.Text.Json;
using AtlasProject.Models;

namespace AtlasProject.Services
{
    public class MessageProcessor : IMessageProcessor
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public MessageProcessor(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<AssistantResponse> ProcessMessageAsync(
            UserMessage message)
        {
            // Ollama servisine gönderilecek istek için HTTP istemcisi oluşturulur
            var client = _httpClientFactory.CreateClient();

            var request = new OllamaRequest
            {
                Model = _configuration["Ollama:Model"]!,
                Prompt = message.Message,
                Stream = false
            };

            var content = new StringContent(
                JsonSerializer.Serialize(request),
                Encoding.UTF8,
                "application/json");

            // Mesaj Ollama API'sine gönderilir
            var response = await client.PostAsync(
                $"{_configuration["Ollama:BaseUrl"]}/api/generate",
                content);

            response.EnsureSuccessStatusCode();

            var json =
                await response.Content.ReadAsStringAsync();

            var ollamaResponse =
                JsonSerializer.Deserialize<OllamaResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return new AssistantResponse
            {
                Response = ollamaResponse?.Response ??
                           "Yanıt üretilemedi.",
                CreatedAt = DateTime.UtcNow
            };
        }



    }
}