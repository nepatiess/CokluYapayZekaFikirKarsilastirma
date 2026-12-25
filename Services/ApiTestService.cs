using System;
using System.Net.Http;
using System.Net.Http.Headers;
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
            TestAsync(int provider, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                return (false, "Anahtar eksik");

            try
            {
                string url = provider switch
                {
                    0 => "https://generativelanguage.googleapis.com/v1beta/models",
                    1 => "https://api.openai.com/v1/models",
                    2 => "https://api.anthropic.com/v1/models",
                    3 => "https://api.groq.com/openai/v1/models",
                    4 => "https://openrouter.ai/api/v1/key",
                    _ => throw new ArgumentException("Geçersiz sağlayıcı")
                };

                using var request =
                    new HttpRequestMessage(HttpMethod.Get, url);

                if (provider == 0)
                {
                    request.Headers.Add("x-goog-api-key", apiKey);
                }
                else if (provider == 2)
                {
                    request.Headers.Add("x-api-key", apiKey);
                    request.Headers.Add(
                        "anthropic-version", "2023-06-01");
                }
                else
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", apiKey);
                }

                using var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                    return (true, "Başarılı");

                return (false, (int)response.StatusCode switch
                {
                    400 => "Geçersiz istek",
                    401 => "Geçersiz anahtar",
                    402 => "Bakiye yetersiz",
                    403 => "Erişim reddedildi",
                    429 => "Kota / hız sınırı",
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