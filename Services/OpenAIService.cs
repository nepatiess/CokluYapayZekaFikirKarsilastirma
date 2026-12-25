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
    public class OpenAIService : IAIService
    {
        private readonly string apiKey;

        private static readonly HttpClient client = new(
            new HttpClientHandler
            {
                AllowAutoRedirect = false
            })
        {
            Timeout = TimeSpan.FromSeconds(90)
        };

        public OpenAIService(string apiKey)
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
                ModelName = "GPT"
            };

            try
            {
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    result.ErrorMessage = "API anahtarı bulunamadı.";
                    return result;
                }

                var body = new
                {
                    model = "gpt-6-luna",
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = question
                        }
                    },
                    max_completion_tokens = 4096,
                    reasoning_effort = "low",
                    store = false
                };

                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api.openai.com/v1/chat/completions");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                request.Content = JsonContent.Create(body);

                using var response = await client.SendAsync(
                    request, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    string errorJson = await response.Content
                        .ReadAsStringAsync(cancellationToken);

                    result.ErrorMessage =
                        $"HTTP {(int)response.StatusCode}\n{errorJson}";

                    return result;
                }

                string json = await response.Content
                    .ReadAsStringAsync(cancellationToken);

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
                result.ResponseTime = stopwatch.Elapsed.TotalSeconds;
            }

            return result;
        }
    }
}