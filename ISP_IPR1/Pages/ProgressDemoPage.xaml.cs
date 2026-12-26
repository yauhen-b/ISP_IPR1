namespace ISP_IPR1.Pages;

public partial class ProgressDemoPage : ContentPage
{
    private CancellationTokenSource _cts;
    private bool _isCalculating;

    public ProgressDemoPage()
    {
        InitializeComponent();
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (_isCalculating) return;

        _isCalculating = true;
        _cts = new CancellationTokenSource();
        StartButton.IsEnabled = false;
        CancelButton.IsEnabled = true;
        StatusLabel.Text = "Вычисление";
        ProgressBar.Progress = 0;
        PercentLabel.Text = "0%";

        try
        {
            double result = await Task.Run(() => CalculateIntegral(_cts.Token), _cts.Token);
            StatusLabel.Text = result.ToString("F10");
        }
        catch (OperationCanceledException)
        {
            StatusLabel.Text = "Задание отменено";
        }
        finally
        {
            _isCalculating = false;
            StartButton.IsEnabled = true;
            CancelButton.IsEnabled = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        _cts?.Cancel();
    }

    private double CalculateIntegral(CancellationToken token)
    {
        double a = 0.0, b = 1.0;
        double h = 1e-4; 
        long steps = (long)((b - a) / h);
        double sum = 0.0;

        long reportStep = Math.Max(1, steps / 100);
        long nextReport = 0;

        for (long i = 0; i < steps; i++)
        {
            token.ThrowIfCancellationRequested();

            double x = a + (i + 0.5) * h;
            sum += Math.Sin(x) * h;

            double dummy = 1.0;
            for (int j = 0; j < 100000; j++) 
                dummy *= 1.0000001;

            if (i >= nextReport)
            {
                int percent = (int)((double)i / steps * 100);
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    ProgressBar.Progress = percent / 100.0;
                    PercentLabel.Text = $"{percent}%";
                });
                nextReport += reportStep;
            }
        }

        MainThread.BeginInvokeOnMainThread(() =>
        {
            ProgressBar.Progress = 1.0;
            PercentLabel.Text = "100%";
        });

        return sum;
    }
}