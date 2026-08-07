using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SICAVI.DAL.Services
{
    public class AnthropicService
    {
        private readonly HttpClient _http;
        private const string ApiUrl = "https://api.anthropic.com/v1/messages";
        private const string Model = "claude-sonnet-4-20250514";

        private readonly string _apiKey;

        public AnthropicService(string apiKey)
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));

            _http = new HttpClient();
            _http.DefaultRequestHeaders.Add("x-api-key", _apiKey);
            _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
            _http.Timeout = TimeSpan.FromMinutes(3);
        }

        public async IAsyncEnumerable<string> StreamAsync(
            IEnumerable<ChatMessage> messages,
            string systemPrompt = "Eres un asistente de ventas e inventario para una ferretería llamada Mai Hardware Store. Responde en español.",
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            var body = new
            {
                model = Model,
                max_tokens = 1024,
                stream = true,
                system = systemPrompt,
                messages
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl) { Content = content };
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var reader = new System.IO.StreamReader(stream);

            while (!reader.EndOfStream && !ct.IsCancellationRequested)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (!line.StartsWith("data: ")) continue;

                var data = line["data: ".Length..];
                if (data == "[DONE]") yield break;

                string? delta = null;
                try
                {
                    using var doc = JsonDocument.Parse(data);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("type", out var typeEl) &&
                        typeEl.GetString() == "content_block_delta" &&
                        root.TryGetProperty("delta", out var deltaEl) &&
                        deltaEl.TryGetProperty("text", out var textEl))
                    {
                        delta = textEl.GetString();
                    }
                }
                catch (JsonException)
                {
                }

                if (!string.IsNullOrEmpty(delta))
                    yield return delta;
            }
        }

        public async Task<string> SendAsync(
            IEnumerable<ChatMessage> messages,
            string systemPrompt = "Eres un asistente de ventas e inventario para Mai Hardware Store. Responde en español.",
            CancellationToken ct = default)
        {
            var body = new
            {
                model = Model,
                max_tokens = 1024,
                system = systemPrompt,
                messages
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(ApiUrl, content, ct);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(responseJson);

            return doc.RootElement
                      .GetProperty("content")[0]
                      .GetProperty("text")
                      .GetString() ?? string.Empty;
        }
    }
    public class ChatMessage
    {
        public string role { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty;
    }
}