using System;
using System.Collections.Generic;

namespace CokluYapayZekaFikirKarsilastirma.Models
{
    public sealed class ModelStanceRow
    {
        public string Topic { get; set; } = string.Empty;
        public string StanceType { get; set; } = string.Empty;
        public string Models { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
    }

    public sealed class ComparisonResult
    {
        public string Question { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<string> AgreementPoints { get; set; } = new();
        public List<string> DisagreementPoints { get; set; } = new();
        public List<ModelStanceRow> ModelStances { get; set; } = new();
        public string OverallSummary { get; set; } = string.Empty;
        public string RawJson { get; set; } = string.Empty;
    }
}
