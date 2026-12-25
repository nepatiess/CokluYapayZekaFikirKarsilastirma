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
    public class OpenRouterModelService : IAIService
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

        public OpenRouterModelService(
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
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    result.ErrorMessage = "API anahtarı bulunamadı.";
                    return result;
                }

                // Yalnızca ücretsiz modelleri kullan.
                bool isFreeModel =
                    !string.IsNullOrWhiteSpace(modelId) &&
                    (modelId.EndsWith(":free", StringComparison.Ordinal) ||
                     string.Equals(modelId, "openrouter/free", StringComparison.OrdinalIgnoreCase));

                if (!isFreeModel)
                {
                    result.ErrorMessage = "Ücretli model kullanılamaz.";
                    return result;
                }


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
                    max_tokens = 4096
                };

                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://openrouter.ai/api/v1/chat/completions");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                request.Content = JsonContent.Create(body);

                using var response = await client.SendAsync(
                    request, cancellationToken);

                string json = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    result.ErrorMessage =
                        $"HTTP {(int)response.StatusCode}\n" +
                        json.Replace(apiKey, "***");

                    return result;
                }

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
                    result.ErrorMessage = "Model boş cevap döndürdü.";
            }
            catch (OperationCanceledException)
            {
                result.ErrorMessage = "İstek iptal edildi veya zaman aşımı oluştu.";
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