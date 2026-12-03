using RaporOtomasyon.Denetleyiciler;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Ekranlar;

internal class ŞifreSıfırlamaFormu : Form
{
    private readonly ŞifreSıfırlamaDenetleyicisi denetleyici;
    private readonly CancellationTokenSource kapanış = new CancellationTokenSource();
    private readonly TextBox ePostaKutusu;
    private readonly TextBox kodKutusu;
    private readonly TextBox şifreKutusu;
    private readonly TextBox tekrarKutusu;
    private readonly Button kodDüğmesi;
    private readonly Button güncelleDüğmesi;
    private readonly Label durumEtiketi;

    public ŞifreSıfırlamaFormu(ŞifreSıfırlamaDenetleyicisi denetleyici)
    {
        this.denetleyici = denetleyici;
        Text = "Şifremi unuttum";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, 550);
        MinimumSize = new Size(495, 500);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = EkranDüzeni.ArkaPlanRengi;
        ForeColor = EkranDüzeni.MetinRengi;
        Font = new Font("Segoe UI", 10.5f);
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;

        ePostaKutusu = EkranDüzeni.MetinKutusuOluştur("E-posta", Kullanıcı.EPostaSınırı);
        kodKutusu = EkranDüzeni.MetinKutusuOluştur("Doğrulama kodu", 10);
        şifreKutusu = EkranDüzeni.MetinKutusuOluştur("Yeni şifre", Kullanıcı.ŞifreSınırı, true);
        tekrarKutusu = EkranDüzeni.MetinKutusuOluştur("Yeni şifre tekrar", Kullanıcı.ŞifreSınırı, true);
        kodDüğmesi = EkranDüzeni.DüğmeOluştur("Kod gönder", KodGönderTıklandı);
        güncelleDüğmesi = EkranDüzeni.DüğmeOluştur("Şifreyi güncelle", ŞifreyiGüncelleTıklandı, true);

        Button geriDüğmesi = EkranDüzeni.DüğmeOluştur("Girişe dön", GirişeDönTıklandı);
        geriDüğmesi.DialogResult = DialogResult.Cancel;

        durumEtiketi = EkranDüzeni.EtiketOluştur("");
        durumEtiketi.MaximumSize = new Size(390, 0);

        FlowLayoutPanel sayfa = EkranDüzeni.SayfaOluştur("Şifremi unuttum",
            "Kayıtlı e-posta adresinize 6 haneli doğrulama kodu gönderin.");
        sayfa.Controls.Add(EkranDüzeni.EtiketOluştur("E-posta"));
        sayfa.Controls.Add(ePostaKutusu);
        sayfa.Controls.Add(kodDüğmesi);
        sayfa.Controls.Add(EkranDüzeni.EtiketOluştur("Doğrulama kodu (6 haneli)"));
        sayfa.Controls.Add(kodKutusu);
        sayfa.Controls.Add(EkranDüzeni.EtiketOluştur("Yeni şifre"));
        sayfa.Controls.Add(şifreKutusu);
        sayfa.Controls.Add(EkranDüzeni.EtiketOluştur("Yeni şifre tekrar"));
        sayfa.Controls.Add(tekrarKutusu);
        sayfa.Controls.Add(EkranDüzeni.DüğmeSatırıOluştur(güncelleDüğmesi, geriDüğmesi));
        sayfa.Controls.Add(durumEtiketi);
        Controls.Add(sayfa);

        sayfa.Visible = true;
        AcceptButton = kodDüğmesi;
        CancelButton = geriDüğmesi;
        ActiveControl = ePostaKutusu;
    }

    private async void KodGönderTıklandı(object? gönderen, EventArgs olay)
    {
        KontrolleriEtkinleştir(false);
        MesajGöster("Doğrulama kodu gönderiliyor…", false);

        string? hata;
        try
        {
            hata = await denetleyici.KodGönder(ePostaKutusu.Text, kapanış.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception)
        {
            hata = "Kod gönderilirken beklenmeyen bir hata oluştu.";
        }

        if (IsDisposed || kapanış.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            ePostaKutusu.Focus();
            return;
        }

        MesajGöster("6 haneli doğrulama kodu e-posta adresinize gönderildi. Kod 10 dakika geçerlidir.", false, true);
        AcceptButton = güncelleDüğmesi;
        kodKutusu.Focus();
    }

    private async void ŞifreyiGüncelleTıklandı(object? gönderen, EventArgs olay)
    {
        if (şifreKutusu.Text != tekrarKutusu.Text)
        {
            MesajGöster("Yeni şifreler eşleşmiyor.", true);
            tekrarKutusu.Focus();
            return;
        }

        KontrolleriEtkinleştir(false);
        MesajGöster("Şifre güncelleniyor…", false);

        string? hata;
        try
        {
            hata = await denetleyici.ŞifreyiYenile(ePostaKutusu.Text, kodKutusu.Text, şifreKutusu.Text, kapanış.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception)
        {
            hata = "Şifre güncellenirken beklenmeyen bir hata oluştu.";
        }

        if (IsDisposed || kapanış.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        şifreKutusu.Clear();
        tekrarKutusu.Clear();
        DialogResult = DialogResult.OK;
    }

    private void GirişeDönTıklandı(object? gönderen, EventArgs olay)
    {
        Close();
    }

    private void KontrolleriEtkinleştir(bool etkin)
    {
        ePostaKutusu.Enabled = etkin;
        kodKutusu.Enabled = etkin;
        şifreKutusu.Enabled = etkin;
        tekrarKutusu.Enabled = etkin;
        kodDüğmesi.Enabled = etkin;
        güncelleDüğmesi.Enabled = etkin;
    }

    private void MesajGöster(string metin, bool hata, bool başarı = false)
    {
        if (hata)
        {
            durumEtiketi.ForeColor = EkranDüzeni.HataRengi;
        }
        else if (başarı)
        {
            durumEtiketi.ForeColor = EkranDüzeni.BaşarıRengi;
        }
        else
        {
            durumEtiketi.ForeColor = EkranDüzeni.MetinRengi;
        }

        durumEtiketi.Text = metin;
    }

    protected override void OnFormClosing(FormClosingEventArgs olay)
    {
        base.OnFormClosing(olay);
        if (!olay.Cancel)
        {
            kapanış.Cancel();
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs olay)
    {
        kapanış.Dispose();
        base.OnFormClosed(olay);
    }
}
