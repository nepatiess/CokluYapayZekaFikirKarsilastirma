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
    public class ClaudeService : IAIService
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

        public ClaudeService(string apiKey)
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
                ModelName = "Claude"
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
                    model = "claude-haiku-5-5",
                    max_tokens = 2048,
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = question
                        }
                    }
                };

                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api.anthropic.com/v1/messages");

                request.Headers.Add("x-api-key", apiKey);
                request.Headers.Add("anthropic-version", "2023-06-01");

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

                foreach (var item in document.RootElement
                    .GetProperty("content").EnumerateArray())
                {
                    if (item.GetProperty("type").GetString() == "text")
                    {
                        result.ResponseText +=
                            item.GetProperty("text").GetString();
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
                result.ErrorMessage = "Bağlantı hatası.";
            }
            catch (Exception)
            {
                result.ErrorMessage = "Claude cevabı alınamadı.";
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