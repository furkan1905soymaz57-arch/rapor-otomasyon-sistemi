using RaporOtomasyon.Denetleyiciler;
using RaporOtomasyon.Modeller;
using RaporOtomasyon.Ekranlar;

namespace RaporOtomasyon;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        string? bağlantı = Environment.GetEnvironmentVariable("RAPOR_XAMPP_CONNECTION");
        int port = XamppMySql.PortuOku();
        if (string.IsNullOrWhiteSpace(bağlantı) && !XamppMySql.Başlat(port))
        {
            MessageBox.Show("XAMPP MySQL başlatılamadı. XAMPP Kontrol Panelinden MySQL'i başlatıp uygulamayı tekrar açın.",
                "XAMPP MySQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(bağlantı))
        {
            using XamppBağlantıFormu bağlantıFormu = new XamppBağlantıFormu(port);
            if (bağlantıFormu.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            bağlantı = bağlantıFormu.BağlantıMetni;
        }

        MySqlKullanıcıDeposu kullanıcıDeposu = new MySqlKullanıcıDeposu(bağlantı);
        MySqlTabloDeposu tabloDeposu = new MySqlTabloDeposu(bağlantı);
        OturumDenetleyicisi oturum = new OturumDenetleyicisi(kullanıcıDeposu);
        KayıtDenetleyicisi kayıtDenetleyicisi = new KayıtDenetleyicisi(kullanıcıDeposu);
        TabloDenetleyicisi tabloDenetleyicisi = new TabloDenetleyicisi(tabloDeposu);
        ŞifreSıfırlamaDenetleyicisi şifreSıfırlama = new ŞifreSıfırlamaDenetleyicisi(bağlantı);
        AnaForm form = new AnaForm(oturum, kayıtDenetleyicisi, tabloDenetleyicisi, şifreSıfırlama);
        Application.Run(form);
    }
}
