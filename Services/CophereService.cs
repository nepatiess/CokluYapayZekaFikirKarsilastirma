using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CokluYapayZekaFikirKarsilastirma.Models;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public class CohereService : IAIService
    {
        private readonly string apiKey;
        private static readonly HttpClient client = new(new HttpClientHandler
        {
            AllowAutoRedirect = false
        })
        { Timeout = TimeSpan.FromSeconds(90) };

        public CohereService(string apiKey)
        {
            this.apiKey = apiKey;
        }

        public async Task<AIResponse> AskAsync(string question,
            CancellationToken cancellationToken = default)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = new AIResponse { ModelName = "Command (Cohere)" };
            try
            {
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    result.ErrorMessage = "Cohere API anahtarı bulunamadı.";
                    return result;
                }
                using var request = new HttpRequestMessage(HttpMethod.Post,
                    "https://api.cohere.com/v2/chat");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
                request.Content = JsonContent.Create(new
                {
                    model = "command-r7b-12-2024",
                    messages = new[] { new { role = "user", content = question } },
                    max_tokens = 2048,
                    stream = false
                });
                using var response = await client.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    result.ErrorMessage = (int)response.StatusCode switch
                    {
                        400 => "Geçersiz Cohere isteği.",
                        401 or 403 or 498 => "Cohere API anahtarı veya model erişimi geçersiz.",
                        404 => "Cohere modeli bulunamadı.",
                        429 => "Cohere kota veya istek sınırı aşıldı.",
                        _ => $"Cohere API hatası: {(int)response.StatusCode}"
                    };
                    return result;
                }
                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                var parts = new List<string>();
                if (document.RootElement.TryGetProperty("message", out var message) &&
                    message.TryGetProperty("content", out var content) &&
                    content.ValueKind == JsonValueKind.Array)
                {
                    foreach (var part in content.EnumerateArray())
                        if (part.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                            parts.Add(text.GetString() ?? "");
                }
                result.ResponseText = string.Join("\n", parts);
                result.IsSuccess = !string.IsNullOrWhiteSpace(result.ResponseText);
                if (!result.IsSuccess) result.ErrorMessage = "Cohere boş cevap döndürdü.";
            }
            catch (OperationCanceledException) { result.ErrorMessage = "İstek iptal edildi veya zaman aşımı oluştu."; }
            catch (HttpRequestException) { result.ErrorMessage = "Cohere bağlantı hatası."; }
            catch (Exception) { result.ErrorMessage = "Cohere cevabı alınamadı."; }
            finally { result.ResponseTime = stopwatch.Elapsed.TotalSeconds; }
            return result;
        }
    }
}
