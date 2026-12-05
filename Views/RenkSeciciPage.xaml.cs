namespace GorselProgramlamaOdev2.Views;


public partial class RenkSeciciPage : ContentPage
{
    private readonly Random _random = new();

    public RenkSeciciPage()
    {
        InitializeComponent();
        RengiGuncelle();
    }

   
    private void OnRgbSliderChanged(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    
    private void RengiGuncelle()
    {
        int r = Math.Clamp((int)Math.Round(RedSlider.Value), 0, 255);
        int g = Math.Clamp((int)Math.Round(GreenSlider.Value), 0, 255);
        int b = Math.Clamp((int)Math.Round(BlueSlider.Value), 0, 255);

        RedDegerLabel.Text = r.ToString();
        GreenDegerLabel.Text = g.ToString();
        BlueDegerLabel.Text = b.ToString();

        string renk_kodu = $"#{r:X2}{g:X2}{b:X2}";
        RenkKoduLabel.Text = renk_kodu;

        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

   
    private void OnRastgeleRenkClicked(object sender, EventArgs e)
    {
        RedSlider.Value = _random.Next(0, 256);
        GreenSlider.Value = _random.Next(0, 256);
        BlueSlider.Value = _random.Next(0, 256);
        RengiGuncelle();
    }

  
    private async void OnKopyalaClicked(object sender, EventArgs e)
    {
        try
        {
            string renk_kodu = RenkKoduLabel.Text ?? "#000000";
            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlertAsync("Kopyalandı", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Hata", $"Kopyalama işlemi başarısız oldu: {ex.Message}", "Tamam");
        }
    }
}