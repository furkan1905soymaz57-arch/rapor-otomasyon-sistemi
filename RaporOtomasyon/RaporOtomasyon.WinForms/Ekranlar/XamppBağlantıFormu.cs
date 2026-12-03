using MySqlConnector;

namespace RaporOtomasyon.Ekranlar;

internal class XamppBağlantıFormu : Form
{
    private readonly int port;
    private readonly TextBox şifreKutusu;
    private readonly Button bağlanDüğmesi;
    private readonly Label mesajEtiketi;

    public string BağlantıMetni { get; private set; } = "";

    public XamppBağlantıFormu(int port)
    {
        this.port = port;
        Text = "XAMPP bağlantısı";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(540, 310);
        BackColor = EkranDüzeni.ArkaPlanRengi;
        ForeColor = EkranDüzeni.MetinRengi;
        Font = new Font("Segoe UI", 10.5f);

        FlowLayoutPanel sayfa = EkranDüzeni.SayfaOluştur("XAMPP bağlantısı",
            "Bu oturum için rapor_app hesabının XAMPP veritabanı parolasını girin.");
        şifreKutusu = EkranDüzeni.MetinKutusuOluştur("XAMPP parolası", 256, true);
        bağlanDüğmesi = EkranDüzeni.DüğmeOluştur("Bağlan", BağlanDüğmesineTıklandı, true);
        mesajEtiketi = EkranDüzeni.EtiketOluştur("");
        mesajEtiketi.ForeColor = EkranDüzeni.HataRengi;

        sayfa.Controls.Add(EkranDüzeni.EtiketOluştur("XAMPP parolası"));
        sayfa.Controls.Add(şifreKutusu);
        sayfa.Controls.Add(bağlanDüğmesi);
        sayfa.Controls.Add(mesajEtiketi);
        Controls.Add(sayfa);
        sayfa.Visible = true;
        AcceptButton = bağlanDüğmesi;
        ActiveControl = şifreKutusu;
    }

    private async void BağlanDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        if (şifreKutusu.Text.Length == 0)
        {
            mesajEtiketi.Text = "XAMPP parolasını girin.";
            return;
        }

        string bağlantıMetni = XamppMySql.BağlantıMetniOluştur(port, şifreKutusu.Text);
        bağlanDüğmesi.Enabled = false;
        şifreKutusu.Enabled = false;
        mesajEtiketi.Text = "Bağlanıyor…";

        try
        {
            using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
            await bağlantı.OpenAsync();
            if (!IsDisposed)
            {
                BağlantıMetni = bağlantıMetni;
                şifreKutusu.Clear();
                DialogResult = DialogResult.OK;
            }
        }
        catch (MySqlException hata)
        {
            if (IsDisposed)
            {
                return;
            }

            mesajEtiketi.Text = "XAMPP veritabanına bağlanılamadı. XAMPP’de MySQL’i ve bağlantı portunu kontrol edin.";
            if (hata.ErrorCode == MySqlErrorCode.AccessDenied)
            {
                mesajEtiketi.Text = "rapor_app parolasını veya XAMPP’deki hesap kurulumunu kontrol edin.";
            }

            bağlanDüğmesi.Enabled = true;
            şifreKutusu.Enabled = true;
            şifreKutusu.SelectAll();
            şifreKutusu.Focus();
        }
    }
}
