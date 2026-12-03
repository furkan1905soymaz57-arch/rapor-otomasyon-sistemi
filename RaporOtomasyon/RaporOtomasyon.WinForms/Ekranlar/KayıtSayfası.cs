using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Ekranlar;

internal class KayıtSayfası
{
    private readonly Button geriDüğmesi;

    public Panel SayfaPaneli { get; }
    public TextBox KullanıcıAdıKutusu { get; }
    public TextBox EPostaKutusu { get; }
    public TextBox ŞifreKutusu { get; }
    public Button KayıtDüğmesi { get; }
    public Label MesajEtiketi { get; }

    public KayıtSayfası(EventHandler kayıtTıklaması, EventHandler geriTıklaması)
    {
        KullanıcıAdıKutusu = EkranDüzeni.MetinKutusuOluştur("Kullanıcı adı", Kullanıcı.KullanıcıAdıSınırı);
        EPostaKutusu = EkranDüzeni.MetinKutusuOluştur("E-posta", Kullanıcı.EPostaSınırı);
        ŞifreKutusu = EkranDüzeni.MetinKutusuOluştur("Şifre", Kullanıcı.ŞifreSınırı, true);
        KayıtDüğmesi = EkranDüzeni.DüğmeOluştur("Kayıt ol", kayıtTıklaması, true);
        geriDüğmesi = EkranDüzeni.DüğmeOluştur("Girişe dön", geriTıklaması);

        MesajEtiketi = EkranDüzeni.EtiketOluştur("");
        MesajEtiketi.ForeColor = EkranDüzeni.HataRengi;
        MesajEtiketi.MaximumSize = new Size(330, 0);

        PictureBox logo = EkranDüzeni.LogoOluştur(200, 64);
        logo.Margin = new Padding(65, 0, 0, 4);

        Label başlık = EkranDüzeni.EtiketOluştur("Kayıt ol");
        başlık.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        başlık.Margin = new Padding(0, 0, 0, 2);

        Label açıklama = EkranDüzeni.EtiketOluştur("Rapor çalışma alanını kullanmak için hesap oluşturun.");
        açıklama.ForeColor = EkranDüzeni.SolukMetinRengi;
        açıklama.Font = new Font("Segoe UI", 10);
        açıklama.MaximumSize = new Size(330, 0);
        açıklama.Margin = new Padding(0, 0, 0, 10);

        FlowLayoutPanel formKutusu = EkranDüzeni.FormKutusuOluştur();
        formKutusu.Controls.Add(logo);
        formKutusu.Controls.Add(EkranDüzeni.AyırıcıÇizgiOluştur(330));
        formKutusu.Controls.Add(başlık);
        formKutusu.Controls.Add(açıklama);
        formKutusu.Controls.Add(EkranDüzeni.EtiketOluştur("Kullanıcı adı"));
        formKutusu.Controls.Add(KullanıcıAdıKutusu);
        formKutusu.Controls.Add(EkranDüzeni.EtiketOluştur("E-posta"));
        formKutusu.Controls.Add(EPostaKutusu);
        formKutusu.Controls.Add(EkranDüzeni.EtiketOluştur("Şifre"));
        formKutusu.Controls.Add(ŞifreKutusu);
        formKutusu.Controls.Add(EkranDüzeni.DüğmeSatırıOluştur(KayıtDüğmesi, geriDüğmesi));
        formKutusu.Controls.Add(MesajEtiketi);

        SayfaPaneli = EkranDüzeni.OrtalanmışKutuSayfasıOluştur(formKutusu);
    }

    public void AlanlarıTemizle()
    {
        KullanıcıAdıKutusu.Clear();
        EPostaKutusu.Clear();
        ŞifreKutusu.Clear();
        MesajEtiketi.Text = "";
    }

    public void KontrolleriEtkinleştir(bool etkin)
    {
        KullanıcıAdıKutusu.Enabled = etkin;
        EPostaKutusu.Enabled = etkin;
        ŞifreKutusu.Enabled = etkin;
        KayıtDüğmesi.Enabled = etkin;
        geriDüğmesi.Enabled = etkin;
    }
}
