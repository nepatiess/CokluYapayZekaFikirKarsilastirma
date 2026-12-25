using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CokluYapayZekaFikirKarsilastirma.Models;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public class CloudflareService : IAIService
    {
        private readonly string apiToken;
        private readonly string accountId;
        private static readonly HttpClient client = new(new HttpClientHandler
        {
            AllowAutoRedirect = false
        })
        { Timeout = TimeSpan.FromSeconds(90) };

        public CloudflareService(string apiToken, string accountId)
        {
            this.apiToken = apiToken;
            this.accountId = accountId;
        }

        public async Task<AIResponse> AskAsync(string question,
            CancellationToken cancellationToken = default)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = new AIResponse { ModelName = "Llama" };
            try
            {
                if (string.IsNullOrWhiteSpace(apiToken) ||
                    !Regex.IsMatch(accountId ?? "", "^[a-fA-F0-9]{32}$"))
                {
                    result.ErrorMessage = "Cloudflare API token veya Account ID eksik ya da geçersiz.";
                    return result;
                }
                using var request = new HttpRequestMessage(HttpMethod.Post,
                    $"https://api.cloudflare.com/client/v4/accounts/{accountId}/ai/run/@cf/meta/llama-3.1-8b-instruct");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiToken.Trim());
                request.Content = JsonContent.Create(new
                {
                    messages = new[] {
                    new { role = "user", content = question } },
                    max_tokens = 2048,
                    stream = false
                });
                using var response = await client.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    result.ErrorMessage = (int)response.StatusCode switch
                    {
                        400 => "Geçersiz Cloudflare isteği.",
                        401 or 403 => "Cloudflare anahtarı veya erişim yetkisi geçersiz.",
                        404 => "Cloudflare modeli veya hesap bulunamadı.",
                        429 => "Cloudflare kota veya istek sınırı aşıldı.",
                        _ => $"Cloudflare API hatası: {(int)response.StatusCode}"
                    };
                    return result;
                }
                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                var root = document.RootElement;
                if (root.TryGetProperty("success", out var success) &&
                    success.ValueKind == JsonValueKind.False)
                {
                    result.ErrorMessage = "Cloudflare isteği başarısız oldu.";
                    return result;
                }
                if (root.TryGetProperty("result", out var output) &&
                    output.TryGetProperty("response", out var answer) &&
                    answer.ValueKind == JsonValueKind.String)
                    result.ResponseText = answer.GetString() ?? "";
                result.IsSuccess = !string.IsNullOrWhiteSpace(result.ResponseText);
                if (!result.IsSuccess) result.ErrorMessage = "Cloudflare boş cevap döndürdü.";
            }
            catch (OperationCanceledException) { result.ErrorMessage = "İstek iptal edildi veya zaman aşımı oluştu."; }
            catch (HttpRequestException) { result.ErrorMessage = "Cloudflare bağlantı hatası."; }
            catch (Exception) { result.ErrorMessage = "Cloudflare cevabı alınamadı."; }
            finally { result.ResponseTime = stopwatch.Elapsed.TotalSeconds; }
            return result;
        }
    }
}
