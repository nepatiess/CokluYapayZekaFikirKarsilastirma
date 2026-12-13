using System.Collections.Generic;

namespace CokluYapayZekaFikirKarsilastirma.Models
{
    public class ComparisonResult
    {
        public List<string> Agreements { get; set; } = new();

        public List<string> Disagreements { get; set; } = new();

        public List<string> PartialAgreements { get; set; } = new();

        public string Summary { get; set; } = "";

        public bool IsSuccess { get; set; }

        public string ErrorMessage { get; set; } = "";
    }
}