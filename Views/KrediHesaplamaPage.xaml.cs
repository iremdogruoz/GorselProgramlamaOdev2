using System.Globalization;

namespace GorselProgramlamaOdev2.Views;


public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();
        VadeLabel.Text = $"{(int)VadeSlider.Value} Ay";
    }

    
    private void OnVadeSliderChanged(object sender, ValueChangedEventArgs e)
    {
        int ay = (int)Math.Round(e.NewValue);
        if ((int)VadeSlider.Value != ay)
        {
            VadeSlider.Value = ay;
        }

        VadeLabel.Text = $"{ay} Ay";
    }

    
    private async void OnHesaplaClicked(object sender, EventArgs e)
    {
        try
        {
            
            if (KrediTuruPicker.SelectedIndex < 0 || KrediTuruPicker.SelectedItem is null)
            {
                await DisplayAlertAsync("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
                return;
            }

            
            string tutarHam = (TutarEntry.Text ?? string.Empty).Trim().Replace(',', '.');
            if (string.IsNullOrWhiteSpace(tutarHam) ||
                !double.TryParse(tutarHam, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) ||
                tutar <= 0)
            {
                await DisplayAlertAsync("Hatalı Giriş", "Lütfen 0'dan büyük geçerli bir kredi tutarı giriniz.", "Tamam");
                return;
            }

            
            string oranHam = (FaizOraniEntry.Text ?? string.Empty).Trim().Replace(',', '.');
            if (string.IsNullOrWhiteSpace(oranHam) ||
                !double.TryParse(oranHam, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) ||
                oran < 0)
            {
                await DisplayAlertAsync("Hatalı Giriş", "Lütfen geçerli bir faiz oranı giriniz.", "Tamam");
                return;
            }

            
            int vade = (int)Math.Round(VadeSlider.Value);
            if (vade <= 0)
            {
                await DisplayAlertAsync("Hatalı Giriş", "Vade süresi en az 1 ay olmalıdır.", "Tamam");
                return;
            }

            
            string secilenTur = KrediTuruPicker.SelectedItem.ToString()!;
            (double kkdf, double bsmv) = secilenTur switch
            {
                "İhtiyaç Kredisi" => (0.15, 0.10),
                "Konut Kredisi" => (0.0, 0.0),
                "Taşıt Kredisi" => (0.15, 0.05),
                "Ticari Kredisi" => (0.0, 0.05),
                _ => (0.0, 0.0)
            };

            
            double brutFaiz = ((oran + (oran * bsmv)) + (oran * kkdf)) / 100.0;
            double taksit;

            if (Math.Abs(brutFaiz) < 1e-12)
            {
                taksit = tutar / vade;
            }
            else
            {
                double usluIfade = Math.Pow(1.0 + brutFaiz, vade);
                taksit = ((usluIfade * brutFaiz) / (usluIfade - 1.0)) * tutar;
            }

            double toplamOdeme = taksit * vade;
            double toplamFaiz = toplamOdeme - tutar;

            
            CultureInfo trCulture = new CultureInfo("tr-TR");
            AylikTaksitLabel.Text = $"Aylık Taksit: {taksit.ToString("N2", trCulture)} TL";
            ToplamOdemeLabel.Text = $"Toplam Ödeme: {toplamOdeme.ToString("N2", trCulture)} TL";
            ToplamFaizLabel.Text = $"Toplam Faiz: {toplamFaiz.ToString("N2", trCulture)} TL";
            SonucKart.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Hata", $"Hesaplama sırasında beklenmeyen bir hata oluştu: {ex.Message}", "Tamam");
        }
    }
}