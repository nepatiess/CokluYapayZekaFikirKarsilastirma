namespace CokluYapayZekaFikirKarsilastirma.Models
{
    public class ApiSettings
    {
        public string GeminiApiKey { get; set; } = "";
        public string OpenAIApiKey { get; set; } = "";
        public string ClaudeApiKey { get; set; } = "";
        public string GroqApiKey { get; set; } = "";
        public string OpenRouterApiKey { get; set; } = "";
        public string CloudflareApiToken { get; set; } = "";
        public string CloudflareAccountId { get; set; } = "";
        public string CohereApiKey { get; set; } = "";
    }
}