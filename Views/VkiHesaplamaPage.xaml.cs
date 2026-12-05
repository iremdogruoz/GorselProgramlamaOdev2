using System.Globalization;

namespace GorselProgramlamaOdev2.Views;


public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        VkiHesapla();
    }

    
    private void OnDegerDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    
    private void VkiHesapla()
    {
        double kilo = KiloSlider.Value;
        double boyCm = BoySlider.Value;

        KiloDegerLabel.Text = $"{kilo.ToString("F1", CultureInfo.InvariantCulture)} kg";
        BoyDegerLabel.Text = $"{boyCm.ToString("F1", CultureInfo.InvariantCulture)} cm";

        
        if (boyCm <= 0)
        {
            VkiSonucLabel.Text = "VKİ: Geçersiz";
            DurumLabel.Text = "Boy değeri 0'dan büyük olmalıdır.";
            DurumLabel.TextColor = Colors.Red;
            return;
        }

        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        string durum;
        Color durumRengi;

        if (vki < 16.0)
        {
            durum = "İleri Düzeyde Zayıf";
            durumRengi = Colors.DarkOrange;
        }
        else if (vki < 17.0)
        {
            durum = "Orta Düzeyde Zayıf";
            durumRengi = Colors.DarkOrange;
        }
        else if (vki < 18.5)
        {
            durum = "Hafif Düzeyde Zayıf";
            durumRengi = Colors.Goldenrod;
        }
        else if (vki < 25.0)
        {
            durum = "Normal Kilolu";
            durumRengi = Colors.ForestGreen;
        }
        else if (vki < 30.0)
        {
            durum = "Hafif Şiman / Fazla Kilolu";
            durumRengi = Colors.Goldenrod;
        }
        else if (vki < 35.0)
        {
            durum = "1. Derecede Obez";
            durumRengi = Colors.OrangeRed;
        }
        else if (vki < 40.0)
        {
            durum = "2. Derecede Obez";
            durumRengi = Colors.Crimson;
        }
        else
        {
            durum = "3. Derecede Obez / Morbid Obez";
            durumRengi = Colors.DarkRed;
        }

        VkiSonucLabel.Text = $"VKİ: {vki.ToString("F2", CultureInfo.InvariantCulture)}";
        DurumLabel.Text = durum;
        DurumLabel.TextColor = durumRengi;
    }
}