using System.Text.Json;
using ISP_IPR1.Models;

namespace ISP_IPR1.Services;

public class RateService : IRateService
{
    private readonly HttpClient _httpClient;

    public RateService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public IEnumerable<Rate> GetRates(DateTime date)
    {
        string url = $"https://api.nbrb.by/exrates/rates?ondate={date:yyyy-MM-dd}&periodicity=0";
        var response = _httpClient.GetStringAsync(url).GetAwaiter().GetResult();
        var rates = JsonSerializer.Deserialize<List<Rate>>(response);

        var allowed = new HashSet<string> { "RUB", "EUR", "USD", "CHF", "CNY", "GBP" };
        return rates?.Where(r => allowed.Contains(r.Cur_Abbreviation)) ?? Enumerable.Empty<Rate>();
    }
}