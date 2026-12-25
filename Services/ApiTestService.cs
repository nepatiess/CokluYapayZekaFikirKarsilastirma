using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public static class ApiTestService
    {
        private static readonly HttpClient client = new(
            new HttpClientHandler
            {
                AllowAutoRedirect = false
            })
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        public static async Task<(bool Success, string Message)>
            TestAsync(
                int provider,
                string apiKey,
                string accountId = "")
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                return (false, "Anahtar eksik");

            // Cloudflare Account ID kontrolü
            if (provider == 5 &&
                (accountId.Length != 32 ||
                 !accountId.All(Uri.IsHexDigit)))
            {
                return (false, "Account ID geçersiz");
            }

            try
            {
                string url = provider switch
                {
                    // Gemini
                    0 => "https://generativelanguage.googleapis.com/v1beta/models",

                    // OpenAI
                    1 => "https://api.openai.com/v1/models",

                    // Claude
                    2 => "https://api.anthropic.com/v1/models",

                    // Groq
                    3 => "https://api.groq.com/openai/v1/models",

                    // OpenRouter
                    4 => "https://openrouter.ai/api/v1/key",

                    // Cloudflare
                    5 => $"https://api.cloudflare.com/client/v4/accounts/{accountId}/ai/models/search",

                    // Cohere
                    6 => "https://api.cohere.com/v1/check-api-key",

                    _ => throw new ArgumentException(
                        "Geçersiz sağlayıcı")
                };

                // Cohere POST, diğerleri GET kullanıyor.
                HttpMethod method = provider == 6
                    ? HttpMethod.Post
                    : HttpMethod.Get;

                using var request =
                    new HttpRequestMessage(method, url);

                if (provider == 0)
                {
                    request.Headers.Add(
                        "x-goog-api-key", apiKey);
                }
                else if (provider == 2)
                {
                    request.Headers.Add(
                        "x-api-key", apiKey);

                    request.Headers.Add(
                        "anthropic-version", "2023-06-01");
                }
                else
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue(
                            "Bearer", apiKey);
                }

                using var response =
                    await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    // Cloudflare ve Cohere cevaplarını doğrula.
                    if (provider == 5 || provider == 6)
                    {
                        string json =
                            await response.Content
                            .ReadAsStringAsync();

                        using JsonDocument document =
                            JsonDocument.Parse(json);

                        string propertyName =
                            provider == 5 ? "success" : "valid";

                        bool valid = document.RootElement
                            .TryGetProperty(
                                propertyName, out var value)
                            && value.ValueKind ==
                                JsonValueKind.True;

                        if (!valid)
                        {
                            return (
                                false,
                                "Doğrulama başarısız");
                        }
                    }

                    return (true, "Başarılı");
                }

                return (false, (int)response.StatusCode switch
                {
                    400 => "Geçersiz istek",
                    401 => "Geçersiz anahtar",
                    402 => "Bakiye yetersiz",
                    403 => "Erişim reddedildi",
                    404 => "Adres veya hesap bulunamadı",
                    429 => "Kota / hız sınırı",
                    498 => "Geçersiz anahtar",
                    _ => $"Hata: {(int)response.StatusCode}"
                });
            }
            catch (TaskCanceledException)
            {
                return (false, "Zaman aşımı");
            }
            catch (HttpRequestException)
            {
                return (false, "Bağlantı hatası");
            }
            catch (Exception)
            {
                return (false, "İşlem başarısız");
            }
        }
    }
}