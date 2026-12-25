using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CokluYapayZekaFikirKarsilastirma.Models;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public class GeminiService : IAIService
    {
        private readonly string apiKey;

        private const string Model = "gemini-3.5-flash-lite";

        private static readonly HttpClient client = new(
            new HttpClientHandler
            {
                AllowAutoRedirect = false
            })
        {
            Timeout = TimeSpan.FromSeconds(60)
        };

        public GeminiService(string apiKey)
        {
            this.apiKey = apiKey;
        }

        public async Task<AIResponse> AskAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            AIResponse result = new AIResponse
            {
                ModelName = "Gemini"
            };

            try
            {
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    result.ErrorMessage = "API anahtarı bulunamadı.";
                    return result;
                }

                string url =
                    $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent";

                var body = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = question }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        maxOutputTokens = 2048
                    }
                };

                using var request = new HttpRequestMessage(
                    HttpMethod.Post, url);

                request.Headers.Add("x-goog-api-key", apiKey);
                request.Content = JsonContent.Create(body);

                using var response = await client.SendAsync(
                    request, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    result.ErrorMessage = (int)response.StatusCode switch
                    {
                        400 => "Geçersiz istek",
                        401 => "API anahtarı geçersiz",
                        403 => "Erişim reddedildi",
                        404 => "Model kullanılamıyor",
                        429 => "API kota veya hız sınırı aşıldı",
                        _ => $"API hatası: {(int)response.StatusCode}"
                    };

                    return result;
                }

                string json = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                using JsonDocument document = JsonDocument.Parse(json);

                var parts = document.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts");

                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("thought", out var thought)
                        && thought.ValueKind == JsonValueKind.True)
                        continue;

                    if (part.TryGetProperty("text", out var text))
                    {
                        result.ResponseText += text.GetString();
                    }
                }

                result.IsSuccess =
                    !string.IsNullOrWhiteSpace(result.ResponseText);

                if (!result.IsSuccess)
                    result.ErrorMessage = "Model boş cevap döndürdü.";
            }
            catch (OperationCanceledException)
            {
                result.ErrorMessage = "İstek iptal edildi veya zaman aşımı oluştu.";
            }
            catch (HttpRequestException)
            {
                result.ErrorMessage = "İnternet bağlantısı hatası.";
            }
            catch (Exception)
            {
                result.ErrorMessage = "Model cevabı alınamadı veya okunamadı.";
            }
            finally
            {
                stopwatch.Stop();
                result.ResponseTime = stopwatch.Elapsed.TotalSeconds;
            }

            return result;
        }
    }
}