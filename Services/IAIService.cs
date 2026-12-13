using System.Threading;
using System.Threading.Tasks;
using CokluYapayZekaFikirKarsilastirma.Models;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public interface IAIService
    {
        Task<AIResponse> AskAsync(
            string question,
            CancellationToken cancellationToken = default);
    }
}