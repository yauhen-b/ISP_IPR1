using ISP_IPR1.Models;
using ISP_IPR1.Services;
using System.Collections.ObjectModel;


namespace ISP_IPR1.Pages;

public partial class CurrencyConverterPage : ContentPage
{
    private readonly IRateService _rateService;
    public ObservableCollection<RateItem> Rates { get; } = new();

    public CurrencyConverterPage(IRateService rateService)
    {
        InitializeComponent();
        _rateService = rateService;
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRatesAsync();
    }

    private async Task LoadRatesAsync()
    {
        try
        {
            var list = _rateService.GetRates(DatePicker.Date).ToList();
            Rates.Clear();
            foreach (var r in list)
            {
                Rates.Add(new RateItem
                {
                    Rate = r,
                    DisplayName = $"{r.Cur_Abbreviation} — {r.Cur_Name}"
                });
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить курсы: {ex.Message}", "OK");
        }
    }

    private void OnConvertToCurrencyClicked(object sender, EventArgs e)
    {
        if (CurrencyPicker.SelectedItem is not RateItem item) return;
        if (!decimal.TryParse(AmountEntry.Text, out var amount)) return;

        var rate = item.Rate;
        decimal ratePerUnit = rate.Cur_OfficialRate / rate.Cur_Scale;
        decimal result = amount / ratePerUnit;
        ResultLabel.Text = $"{amount:F2} BYN = {result:F2} {rate.Cur_Abbreviation}";
    }

    private void OnConvertToBynClicked(object sender, EventArgs e)
    {
        if (CurrencyPicker.SelectedItem is not RateItem item) return;
        if (!decimal.TryParse(AmountEntry.Text, out var amount)) return;

        var rate = item.Rate;
        decimal ratePerUnit = rate.Cur_OfficialRate / rate.Cur_Scale;
        decimal result = amount * ratePerUnit;
        ResultLabel.Text = $"{amount:F2} {rate.Cur_Abbreviation} = {result:F2} BYN";
    }
}

public class RateItem
{
    public Rate Rate { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}