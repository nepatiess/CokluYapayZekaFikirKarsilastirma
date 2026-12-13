using System;
using System.Collections.Generic;

namespace CokluYapayZekaFikirKarsilastirma.Models
{
    public class Question
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<AIResponse> Responses { get; set; } = new();
    }
}