namespace CokluYapayZekaFikirKarsilastirma.Models
{
    public class AIResponse
    {
        public string ModelName { get; set; } = "";
        public string ResponseText { get; set; } = "";
        public double ResponseTime { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}