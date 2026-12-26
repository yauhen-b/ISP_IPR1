using ISP_IPR1.Models;

namespace ISP_IPR1.Services;

public interface IRateService
{
    IEnumerable<Rate> GetRates(DateTime date);
}