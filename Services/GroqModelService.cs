using System;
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
    public class GroqModelService : IAIService
    {
        private readonly string apiKey;
        private readonly string modelId;
        private readonly string modelName;

        private static readonly HttpClient client = new(
            new HttpClientHandler
            {
                AllowAutoRedirect = false
            })
        {
            Timeout = TimeSpan.FromSeconds(90)
        };

        public GroqModelService(
            string apiKey,
            string modelId,
            string modelName)
        {
            this.apiKey = apiKey;
            this.modelId = modelId;
            this.modelName = modelName;
        }

        public async Task<AIResponse> AskAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            AIResponse result = new AIResponse
            {
                ModelName = modelName
            };

            try
            {
                // API anahtarı kontrolü
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    result.ErrorMessage = "API anahtarı bulunamadı.";
                    return result;
                }

                // API'ye gönderilecek istek
                var body = new
                {
                    model = modelId,
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = question
                        }
                    },
                    max_completion_tokens = 4096
                };

                // Groq API adresi
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api.groq.com/openai/v1/chat/completions");

                // API anahtarının eklenmesi
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                request.Content = JsonContent.Create(body);

                // İsteğin gönderilmesi
                using var response = await client.SendAsync(
                    request, cancellationToken);

                string json = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                // Hata kontrolü
                if (!response.IsSuccessStatusCode)
                {
                    result.ErrorMessage =
                        $"HTTP {(int)response.StatusCode}\n" +
                        json.Replace(apiKey, "***");

                    return result;
                }

                // JSON cevabının okunması
                using JsonDocument document =
                    JsonDocument.Parse(json);

                result.ResponseText = document.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "";

                result.IsSuccess =
                    !string.IsNullOrWhiteSpace(result.ResponseText);

                if (!result.IsSuccess)
                {
                    result.ErrorMessage =
                        "Model boş cevap döndürdü.";
                }
            }
            catch (OperationCanceledException)
            {
                result.ErrorMessage =
                    "İstek iptal edildi veya zaman aşımı oluştu.";
            }
            catch (HttpRequestException)
            {
                result.ErrorMessage = "Bağlantı hatası.";
            }
            catch (Exception)
            {
                result.ErrorMessage = "Model cevabı alınamadı.";
            }
            finally
            {
                stopwatch.Stop();

                result.ResponseTime =
                    stopwatch.Elapsed.TotalSeconds;
            }

            return result;
        }
    }
}