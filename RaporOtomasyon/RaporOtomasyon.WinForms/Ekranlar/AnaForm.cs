using RaporOtomasyon.Denetleyiciler;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Ekranlar;

public class AnaForm : Form
{
    private readonly OturumDenetleyicisi oturum;
    private readonly KayıtDenetleyicisi kayıtDenetleyicisi;
    private readonly TabloDenetleyicisi tabloDenetleyicisi;
    private readonly ŞifreSıfırlamaDenetleyicisi şifreSıfırlama;
    private readonly CancellationTokenSource kapanışİptali = new CancellationTokenSource();

    private readonly Panel girişSayfası;
    private readonly KayıtSayfası kayıtSayfası;
    private readonly Panel çalışmaKabuğu;
    private readonly Panel içerikPaneli;
    private readonly FlowLayoutPanel anaSayfa;
    private readonly TabloSayfası tabloSayfası;
    private readonly Panel yönetimSayfası;
    private readonly RaporSayfası raporSayfası;
    private Panel? açıkİçSayfa;

    private readonly TextBox kullanıcıAdıKutusu;
    private readonly TextBox şifreKutusu;
    private readonly Button girişDüğmesi;
    private readonly Button kayıtEkranıDüğmesi;
    private readonly LinkLabel şifremiUnuttumBağlantısı;
    private readonly Label girişMesajı;

    private readonly Button menüAnaSayfaDüğmesi;
    private readonly Button menüTablolarDüğmesi;
    private readonly Button menüRaporDüğmesi;
    private readonly Button menüYönetimDüğmesi;
    private readonly Font normalMenüYazıTipi = new Font("Segoe UI", 10.5f, FontStyle.Regular);
    private readonly Font aktifMenüYazıTipi = new Font("Segoe UI", 10.5f, FontStyle.Bold);
    private readonly Label solMenüKullanıcıAdı;
    private readonly Label solMenüRol;

    private readonly Label anaBaşlıkEtiketi;
    private readonly Button raporDüğmesi;
    private readonly Button anaTablolarDüğmesi;

    private readonly Label yöneticiKullanıcıSayısıEtiketi;
    private readonly Label kullanıcıListesiDurumu;
    private readonly Button kullanıcıYenileDüğmesi;
    private readonly DataGridView kullanıcıTablosu;
    private readonly TextBox yönetimKullanıcıAdıKutusu;
    private readonly TextBox yönetimEPostaKutusu;
    private readonly TextBox yönetimŞifreKutusu;
    private readonly ComboBox yönetimRolKutusu;
    private readonly CheckBox yönetimAktifKutusu;
    private readonly Button yönetimEkleDüğmesi;
    private readonly Button yönetimGüncelleDüğmesi;
    private readonly Button yönetimSilDüğmesi;
    private readonly Button yönetimTemizleDüğmesi;
    private readonly Label yönetimMesajEtiketi;

    private List<KullanıcıÖzeti> kullanıcıListesi = new List<KullanıcıÖzeti>();
    private int? seçiliKullanıcıKimliği;
    private bool kullanıcıTablosuYükleniyor;

    public AnaForm(OturumDenetleyicisi oturum, KayıtDenetleyicisi kayıtDenetleyicisi,
        TabloDenetleyicisi tabloDenetleyicisi, ŞifreSıfırlamaDenetleyicisi şifreSıfırlama)
    {
        this.oturum = oturum;
        this.kayıtDenetleyicisi = kayıtDenetleyicisi;
        this.tabloDenetleyicisi = tabloDenetleyicisi;
        this.şifreSıfırlama = şifreSıfırlama;

        Text = "Rapor Otomasyon Sistemi";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(980, 700);
        MinimumSize = new Size(860, 620);
        BackColor = EkranDüzeni.ArkaPlanRengi;
        ForeColor = EkranDüzeni.MetinRengi;
        Font = new Font("Segoe UI", 10.5f);
        AutoScaleMode = AutoScaleMode.Dpi;

        kullanıcıAdıKutusu = EkranDüzeni.MetinKutusuOluştur("Kullanıcı adı", Kullanıcı.KullanıcıAdıSınırı);
        şifreKutusu = EkranDüzeni.MetinKutusuOluştur("Şifre", Kullanıcı.ŞifreSınırı, true);
        girişDüğmesi = EkranDüzeni.DüğmeOluştur("Giriş yap", GirişDüğmesineTıklandı, true);
        kayıtEkranıDüğmesi = EkranDüzeni.DüğmeOluştur("Kayıt ol", KayıtEkranıDüğmesineTıklandı);
        şifremiUnuttumBağlantısı = new LinkLabel();
        şifremiUnuttumBağlantısı.Text = "Şifremi unuttum";
        şifremiUnuttumBağlantısı.AutoSize = true;
        şifremiUnuttumBağlantısı.LinkColor = EkranDüzeni.VurguRengi;
        şifremiUnuttumBağlantısı.Margin = new Padding(0, 8, 0, 4);
        şifremiUnuttumBağlantısı.LinkClicked += ŞifremiUnuttumTıklandı;
        girişMesajı = EkranDüzeni.EtiketOluştur("");
        girişMesajı.ForeColor = EkranDüzeni.HataRengi;
        girişMesajı.MaximumSize = new Size(330, 0);

        girişSayfası = GirişSayfasınıOluştur();
        kayıtSayfası = new KayıtSayfası(KayıtDüğmesineTıklandı, GirişeDönDüğmesineTıklandı);

        menüAnaSayfaDüğmesi = EkranDüzeni.MenüDüğmesiOluştur("Ana sayfa", MenüAnaSayfaTıklandı);
        menüTablolarDüğmesi = EkranDüzeni.MenüDüğmesiOluştur("Tablolarım", TablolarDüğmesineTıklandı);
        menüRaporDüğmesi = EkranDüzeni.MenüDüğmesiOluştur("Rapor önizlemesi", RaporDüğmesineTıklandı);
        menüYönetimDüğmesi = EkranDüzeni.MenüDüğmesiOluştur("Yönetim alanı", YönetimDüğmesineTıklandı);
        solMenüKullanıcıAdı = EkranDüzeni.EtiketOluştur("");
        solMenüRol = EkranDüzeni.EtiketOluştur("");

        anaBaşlıkEtiketi = EkranDüzeni.EtiketOluştur("Hoş geldiniz");
        raporDüğmesi = EkranDüzeni.DüğmeOluştur("Rapor önizlemesi hazırla", RaporDüğmesineTıklandı, true);
        anaTablolarDüğmesi = EkranDüzeni.DüğmeOluştur("Tablolarımı aç", TablolarDüğmesineTıklandı);
        anaSayfa = AnaSayfayıOluştur();

        tabloSayfası = new TabloSayfası(tabloDenetleyicisi, kapanışİptali.Token);

        yöneticiKullanıcıSayısıEtiketi = EkranDüzeni.EtiketOluştur("Kayıtlı kullanıcılar: -");
        kullanıcıListesiDurumu = EkranDüzeni.EtiketOluştur("Kullanıcı listesi yüklenmedi.");
        kullanıcıYenileDüğmesi = EkranDüzeni.DüğmeOluştur("Yenile", KullanıcılarıYenileTıklandı);
        kullanıcıYenileDüğmesi.MinimumSize = new Size(88, 30);
        kullanıcıTablosu = new DataGridView();

        yönetimKullanıcıAdıKutusu = new TextBox();
        yönetimKullanıcıAdıKutusu.AccessibleName = "Kullanıcı adı";
        yönetimKullanıcıAdıKutusu.Width = 175;
        yönetimKullanıcıAdıKutusu.MaxLength = Kullanıcı.KullanıcıAdıSınırı;

        yönetimEPostaKutusu = new TextBox();
        yönetimEPostaKutusu.AccessibleName = "E-posta";
        yönetimEPostaKutusu.Width = 195;
        yönetimEPostaKutusu.MaxLength = Kullanıcı.EPostaSınırı;

        yönetimŞifreKutusu = new TextBox();
        yönetimŞifreKutusu.AccessibleName = "Şifre";
        yönetimŞifreKutusu.Width = 175;
        yönetimŞifreKutusu.MaxLength = Kullanıcı.ŞifreSınırı;
        yönetimŞifreKutusu.UseSystemPasswordChar = true;

        yönetimRolKutusu = new ComboBox();
        yönetimRolKutusu.AccessibleName = "Rol";
        yönetimRolKutusu.DropDownStyle = ComboBoxStyle.DropDownList;
        yönetimRolKutusu.Width = 195;
        yönetimRolKutusu.Items.Add("Kullanıcı");
        yönetimRolKutusu.Items.Add("Yönetici");
        yönetimRolKutusu.SelectedIndex = 0;

        yönetimAktifKutusu = new CheckBox();
        yönetimAktifKutusu.Text = "Aktif hesap";
        yönetimAktifKutusu.AutoSize = true;
        yönetimAktifKutusu.Checked = true;
        yönetimAktifKutusu.Margin = new Padding(0, 4, 0, 0);

        yönetimEkleDüğmesi = KüçükDüğme("Kullanıcı ekle", YönetimKullanıcıEkleTıklandı, true);
        yönetimGüncelleDüğmesi = KüçükDüğme("Güncelle", YönetimKullanıcıGüncelleTıklandı);
        yönetimSilDüğmesi = KüçükDüğme("Sil", YönetimKullanıcıSilTıklandı);
        yönetimSilDüğmesi.ForeColor = EkranDüzeni.HataRengi;
        yönetimTemizleDüğmesi = KüçükDüğme("Temizle", YönetimKullanıcıTemizleTıklandı);

        yönetimMesajEtiketi = EkranDüzeni.EtiketOluştur("");
        yönetimMesajEtiketi.Font = new Font("Segoe UI", 9.5f);
        yönetimMesajEtiketi.MaximumSize = new Size(560, 0);
        yönetimMesajEtiketi.Margin = new Padding(0, 4, 0, 0);

        yönetimSayfası = YönetimSayfasınıOluştur();
        raporSayfası = new RaporSayfası(GeriDüğmesineTıklandı);

        içerikPaneli = new Panel();
        içerikPaneli.Dock = DockStyle.Fill;
        içerikPaneli.BackColor = EkranDüzeni.ArkaPlanRengi;
        içerikPaneli.Controls.Add(anaSayfa);
        içerikPaneli.Controls.Add(tabloSayfası.SayfaPaneli);
        içerikPaneli.Controls.Add(raporSayfası.SayfaPaneli);
        içerikPaneli.Controls.Add(yönetimSayfası);

        çalışmaKabuğu = ÇalışmaKabuğunuOluştur();

        Controls.Add(girişSayfası);
        Controls.Add(kayıtSayfası.SayfaPaneli);
        Controls.Add(çalışmaKabuğu);
        GirişEkranınıGöster();
    }

    private Panel GirişSayfasınıOluştur()
    {
        PictureBox girişLogosu = EkranDüzeni.LogoOluştur(200, 64);
        girişLogosu.Margin = new Padding(65, 0, 0, 4);

        Label girişBaşlığı = EkranDüzeni.EtiketOluştur("Oturum aç");
        girişBaşlığı.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        girişBaşlığı.Margin = new Padding(0, 0, 0, 2);

        Label girişAçıklaması = EkranDüzeni.EtiketOluştur("Rapor çalışma alanına erişmek için hesabınızla giriş yapın.");
        girişAçıklaması.ForeColor = EkranDüzeni.SolukMetinRengi;
        girişAçıklaması.Font = new Font("Segoe UI", 10);
        girişAçıklaması.MaximumSize = new Size(330, 0);
        girişAçıklaması.Margin = new Padding(0, 0, 0, 10);

        FlowLayoutPanel girişKutusu = EkranDüzeni.FormKutusuOluştur();
        girişKutusu.Controls.Add(girişLogosu);
        girişKutusu.Controls.Add(EkranDüzeni.AyırıcıÇizgiOluştur(330));
        girişKutusu.Controls.Add(girişBaşlığı);
        girişKutusu.Controls.Add(girişAçıklaması);
        girişKutusu.Controls.Add(EkranDüzeni.EtiketOluştur("Kullanıcı adı"));
        girişKutusu.Controls.Add(kullanıcıAdıKutusu);
        girişKutusu.Controls.Add(EkranDüzeni.EtiketOluştur("Şifre"));
        girişKutusu.Controls.Add(şifreKutusu);
        girişKutusu.Controls.Add(EkranDüzeni.DüğmeSatırıOluştur(girişDüğmesi, kayıtEkranıDüğmesi));
        girişKutusu.Controls.Add(şifremiUnuttumBağlantısı);
        girişKutusu.Controls.Add(girişMesajı);

        return EkranDüzeni.OrtalanmışKutuSayfasıOluştur(girişKutusu);
    }

    private Panel ÇalışmaKabuğunuOluştur()
    {
        PictureBox menüLogosu = EkranDüzeni.LogoOluştur(160, 50);
        menüLogosu.Location = new Point(27, 16);

        Panel üstÇizgi = new Panel();
        üstÇizgi.Dock = DockStyle.Bottom;
        üstÇizgi.Height = 1;
        üstÇizgi.BackColor = EkranDüzeni.ÇizgiRengi;

        Panel menüÜstBölüm = new Panel();
        menüÜstBölüm.Dock = DockStyle.Top;
        menüÜstBölüm.Height = 82;
        menüÜstBölüm.BackColor = Color.White;
        menüÜstBölüm.Controls.Add(menüLogosu);
        menüÜstBölüm.Controls.Add(üstÇizgi);

        FlowLayoutPanel menüListesi = new FlowLayoutPanel();
        menüListesi.Dock = DockStyle.Fill;
        menüListesi.FlowDirection = FlowDirection.TopDown;
        menüListesi.WrapContents = false;
        menüListesi.Padding = new Padding(12, 14, 12, 10);
        menüListesi.BackColor = Color.White;
        menüListesi.Controls.Add(menüAnaSayfaDüğmesi);
        menüListesi.Controls.Add(menüTablolarDüğmesi);
        menüListesi.Controls.Add(menüRaporDüğmesi);
        menüListesi.Controls.Add(menüYönetimDüğmesi);

        Panel altÇizgi = new Panel();
        altÇizgi.Dock = DockStyle.Top;
        altÇizgi.Height = 1;
        altÇizgi.BackColor = EkranDüzeni.ÇizgiRengi;

        solMenüKullanıcıAdı.Font = new Font("Segoe UI Semibold", 10);
        solMenüKullanıcıAdı.Margin = new Padding(0, 4, 0, 0);

        solMenüRol.Font = new Font("Segoe UI", 9);
        solMenüRol.ForeColor = EkranDüzeni.SolukMetinRengi;
        solMenüRol.Margin = new Padding(0, 0, 0, 8);

        Button oturumuKapatDüğmesi = EkranDüzeni.DüğmeOluştur("Oturumu kapat", OturumuKapatDüğmesineTıklandı);
        oturumuKapatDüğmesi.AutoSize = false;
        oturumuKapatDüğmesi.Size = new Size(184, 34);
        oturumuKapatDüğmesi.Margin = new Padding(0);

        FlowLayoutPanel altİçerik = new FlowLayoutPanel();
        altİçerik.Dock = DockStyle.Fill;
        altİçerik.FlowDirection = FlowDirection.TopDown;
        altİçerik.WrapContents = false;
        altİçerik.Padding = new Padding(14, 8, 14, 10);
        altİçerik.Controls.Add(solMenüKullanıcıAdı);
        altİçerik.Controls.Add(solMenüRol);
        altİçerik.Controls.Add(oturumuKapatDüğmesi);

        Panel menüAltBölüm = new Panel();
        menüAltBölüm.Dock = DockStyle.Bottom;
        menüAltBölüm.Height = 116;
        menüAltBölüm.BackColor = Color.White;
        menüAltBölüm.Controls.Add(altİçerik);
        menüAltBölüm.Controls.Add(altÇizgi);

        Panel solMenü = new Panel();
        solMenü.Dock = DockStyle.Left;
        solMenü.Width = 215;
        solMenü.BackColor = Color.White;
        solMenü.Controls.Add(menüListesi);
        solMenü.Controls.Add(menüÜstBölüm);
        solMenü.Controls.Add(menüAltBölüm);

        Panel menüÇizgisi = new Panel();
        menüÇizgisi.Dock = DockStyle.Left;
        menüÇizgisi.Width = 1;
        menüÇizgisi.BackColor = EkranDüzeni.ÇizgiRengi;

        Panel kabuk = new Panel();
        kabuk.Dock = DockStyle.Fill;
        kabuk.Visible = false;
        kabuk.Controls.Add(içerikPaneli);
        kabuk.Controls.Add(menüÇizgisi);
        kabuk.Controls.Add(solMenü);
        return kabuk;
    }

    private FlowLayoutPanel AnaSayfayıOluştur()
    {
        FlowLayoutPanel sayfa = new FlowLayoutPanel();
        sayfa.Dock = DockStyle.Fill;
        sayfa.AutoScroll = true;
        sayfa.FlowDirection = FlowDirection.TopDown;
        sayfa.WrapContents = false;
        sayfa.Padding = new Padding(32, 24, 28, 22);
        sayfa.BackColor = EkranDüzeni.ArkaPlanRengi;
        sayfa.Visible = false;

        anaBaşlıkEtiketi.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        anaBaşlıkEtiketi.Margin = new Padding(0, 0, 0, 4);

        Label altBaşlık = EkranDüzeni.EtiketOluştur("Sol menüden tablolarınızı yönetebilir veya rapor önizlemesi hazırlayabilirsiniz.");
        altBaşlık.ForeColor = EkranDüzeni.SolukMetinRengi;
        altBaşlık.Margin = new Padding(0, 0, 0, 18);

        FlowLayoutPanel hızlıİşlemİçerik = new FlowLayoutPanel();
        hızlıİşlemİçerik.Dock = DockStyle.Fill;
        hızlıİşlemİçerik.FlowDirection = FlowDirection.TopDown;
        hızlıİşlemİçerik.WrapContents = false;
        hızlıİşlemİçerik.Controls.Add(EkranDüzeni.EtiketOluştur(
            "Tablolarınıza kayıt ekleyip güncelleyebilir, ardından şablon sütunlarıyla önizleyebilirsiniz."));
        hızlıİşlemİçerik.Controls.Add(EkranDüzeni.DüğmeSatırıOluştur(raporDüğmesi, anaTablolarDüğmesi));

        GroupBox hızlıİşlemKutusu = new GroupBox();
        hızlıİşlemKutusu.Text = "Hızlı işlem";
        hızlıİşlemKutusu.Size = new Size(640, 126);
        hızlıİşlemKutusu.Margin = new Padding(0, 0, 0, 16);
        hızlıİşlemKutusu.Padding = new Padding(14, 8, 14, 10);
        hızlıİşlemKutusu.Controls.Add(hızlıİşlemİçerik);

        FlowLayoutPanel adımlarİçerik = new FlowLayoutPanel();
        adımlarİçerik.Dock = DockStyle.Fill;
        adımlarİçerik.FlowDirection = FlowDirection.TopDown;
        adımlarİçerik.WrapContents = false;
        adımlarİçerik.Controls.Add(EkranDüzeni.EtiketOluştur("1. Tablolarım bölümünden tablo ve kayıt ekleme, düzenleme veya silme yapın."));
        adımlarİçerik.Controls.Add(EkranDüzeni.EtiketOluştur("2. Rapor önizlemesi ekranında veri kaynağını ve şablonu seçin."));
        adımlarİçerik.Controls.Add(EkranDüzeni.EtiketOluştur("3. Sütun eşleştirmesini kontrol edip Önizle düğmesine basın."));

        GroupBox adımlarKutusu = new GroupBox();
        adımlarKutusu.Text = "Kısa kullanım adımları";
        adımlarKutusu.Size = new Size(640, 128);
        adımlarKutusu.Padding = new Padding(14, 8, 14, 10);
        adımlarKutusu.Controls.Add(adımlarİçerik);

        sayfa.Controls.Add(anaBaşlıkEtiketi);
        sayfa.Controls.Add(altBaşlık);
        sayfa.Controls.Add(hızlıİşlemKutusu);
        sayfa.Controls.Add(adımlarKutusu);
        return sayfa;
    }

    private Panel YönetimSayfasınıOluştur()
    {
        Label başlık = EkranDüzeni.EtiketOluştur("Yönetim alanı");
        başlık.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        başlık.Margin = new Padding(0, 0, 0, 2);

        Label açıklama = EkranDüzeni.EtiketOluştur("Sistem özeti, kullanıcı yönetimi ve rapor şablonları.");
        açıklama.ForeColor = EkranDüzeni.SolukMetinRengi;
        açıklama.Margin = new Padding(0, 0, 0, 12);

        FlowLayoutPanel başlıkAlanı = new FlowLayoutPanel();
        başlıkAlanı.Dock = DockStyle.Top;
        başlıkAlanı.FlowDirection = FlowDirection.TopDown;
        başlıkAlanı.WrapContents = false;
        başlıkAlanı.AutoSize = true;
        başlıkAlanı.Controls.Add(başlık);
        başlıkAlanı.Controls.Add(açıklama);

        // Sekme 1: Sistem özeti
        FlowLayoutPanel genelİçerik = new FlowLayoutPanel();
        genelİçerik.Dock = DockStyle.Fill;
        genelİçerik.FlowDirection = FlowDirection.TopDown;
        genelİçerik.WrapContents = false;
        genelİçerik.Controls.Add(yöneticiKullanıcıSayısıEtiketi);
        genelİçerik.Controls.Add(EkranDüzeni.EtiketOluştur("Veri kaynakları: " + RaporÖnizleme.Kaynaklar.Length));
        genelİçerik.Controls.Add(EkranDüzeni.EtiketOluştur("Rapor şablonları: " + RaporÖnizleme.Şablonlar.Length));

        GroupBox genelKutusu = new GroupBox();
        genelKutusu.Text = "Genel durum";
        genelKutusu.Size = new Size(600, 124);
        genelKutusu.Margin = new Padding(0, 0, 0, 16);
        genelKutusu.Padding = new Padding(14, 8, 14, 10);
        genelKutusu.Controls.Add(genelİçerik);

        Label planlamaMetni = new Label();
        planlamaMetni.Dock = DockStyle.Fill;
        planlamaMetni.ForeColor = EkranDüzeni.SolukMetinRengi;
        planlamaMetni.Text = "Şablonları ekleme, düzenleme ve veritabanında saklama işlemleri sonraki geliştirme aşamasında eklenecektir.";
        planlamaMetni.Padding = new Padding(0, 6, 0, 0);

        GroupBox planlamaKutusu = new GroupBox();
        planlamaKutusu.Text = "Planlanan yönetim işlemleri";
        planlamaKutusu.Size = new Size(600, 96);
        planlamaKutusu.Padding = new Padding(14, 8, 14, 8);
        planlamaKutusu.Controls.Add(planlamaMetni);

        FlowLayoutPanel özetSekmeİçeriği = new FlowLayoutPanel();
        özetSekmeİçeriği.Dock = DockStyle.Fill;
        özetSekmeİçeriği.AutoScroll = true;
        özetSekmeİçeriği.FlowDirection = FlowDirection.TopDown;
        özetSekmeİçeriği.WrapContents = false;
        özetSekmeİçeriği.Padding = new Padding(16);
        özetSekmeİçeriği.BackColor = Color.White;
        özetSekmeİçeriği.Controls.Add(genelKutusu);
        özetSekmeİçeriği.Controls.Add(planlamaKutusu);

        TabPage özetSekmesi = new TabPage("Sistem özeti");
        özetSekmesi.BackColor = Color.White;
        özetSekmesi.Controls.Add(özetSekmeİçeriği);

        // Sekme 2: Kullanıcı yönetimi (ekleme, güncelleme, silme)
        kullanıcıListesiDurumu.ForeColor = EkranDüzeni.SolukMetinRengi;
        kullanıcıListesiDurumu.Anchor = AnchorStyles.Left;
        kullanıcıListesiDurumu.Margin = new Padding(0);

        kullanıcıYenileDüğmesi.Anchor = AnchorStyles.Right;
        kullanıcıYenileDüğmesi.Margin = new Padding(0);

        TableLayoutPanel kullanıcıÜstBar = new TableLayoutPanel();
        kullanıcıÜstBar.Dock = DockStyle.Top;
        kullanıcıÜstBar.Height = 38;
        kullanıcıÜstBar.ColumnCount = 2;
        kullanıcıÜstBar.RowCount = 1;
        kullanıcıÜstBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kullanıcıÜstBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kullanıcıÜstBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kullanıcıÜstBar.Controls.Add(kullanıcıListesiDurumu, 0, 0);
        kullanıcıÜstBar.Controls.Add(kullanıcıYenileDüğmesi, 1, 0);

        kullanıcıTablosu.AccessibleName = "Kayıtlı kullanıcılar";
        kullanıcıTablosu.Dock = DockStyle.Fill;
        kullanıcıTablosu.ReadOnly = true;
        kullanıcıTablosu.AllowUserToAddRows = false;
        kullanıcıTablosu.AllowUserToDeleteRows = false;
        kullanıcıTablosu.MultiSelect = false;
        kullanıcıTablosu.RowHeadersVisible = false;
        kullanıcıTablosu.BackgroundColor = Color.White;
        kullanıcıTablosu.BorderStyle = BorderStyle.FixedSingle;
        kullanıcıTablosu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        kullanıcıTablosu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        kullanıcıTablosu.Columns.Add("id", "No");
        kullanıcıTablosu.Columns.Add("kullanici", "Kullanıcı adı");
        kullanıcıTablosu.Columns.Add("eposta", "E-posta");
        kullanıcıTablosu.Columns.Add("rol", "Rol");
        kullanıcıTablosu.Columns.Add("durum", "Durum");
        kullanıcıTablosu.Columns.Add("tarih", "Kayıt tarihi");
        kullanıcıTablosu.Columns[0].FillWeight = 8;
        kullanıcıTablosu.Columns[1].FillWeight = 18;
        kullanıcıTablosu.Columns[2].FillWeight = 30;
        kullanıcıTablosu.Columns[3].FillWeight = 14;
        kullanıcıTablosu.Columns[4].FillWeight = 12;
        kullanıcıTablosu.Columns[5].FillWeight = 18;
        kullanıcıTablosu.SelectionChanged += KullanıcıTablosuSeçimiDeğişti;

        Label şifreNotu = EkranDüzeni.EtiketOluştur("Düzenlerken şifre boş bırakılırsa değişmez.");
        şifreNotu.Font = new Font("Segoe UI", 9);
        şifreNotu.ForeColor = EkranDüzeni.SolukMetinRengi;
        şifreNotu.Margin = new Padding(0, 5, 0, 0);

        TableLayoutPanel kullanıcıFormTablosu = new TableLayoutPanel();
        kullanıcıFormTablosu.AutoSize = true;
        kullanıcıFormTablosu.ColumnCount = 4;
        kullanıcıFormTablosu.RowCount = 3;
        kullanıcıFormTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
        kullanıcıFormTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        kullanıcıFormTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));
        kullanıcıFormTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kullanıcıFormTablosu.Controls.Add(KüçükEtiket("Kullanıcı adı:"), 0, 0);
        kullanıcıFormTablosu.Controls.Add(yönetimKullanıcıAdıKutusu, 1, 0);
        kullanıcıFormTablosu.Controls.Add(KüçükEtiket("E-posta:"), 2, 0);
        kullanıcıFormTablosu.Controls.Add(yönetimEPostaKutusu, 3, 0);
        kullanıcıFormTablosu.Controls.Add(KüçükEtiket("Şifre:"), 0, 1);
        kullanıcıFormTablosu.Controls.Add(yönetimŞifreKutusu, 1, 1);
        kullanıcıFormTablosu.Controls.Add(KüçükEtiket("Rol:"), 2, 1);
        kullanıcıFormTablosu.Controls.Add(yönetimRolKutusu, 3, 1);
        kullanıcıFormTablosu.Controls.Add(yönetimAktifKutusu, 1, 2);
        kullanıcıFormTablosu.Controls.Add(şifreNotu, 2, 2);
        kullanıcıFormTablosu.SetColumnSpan(şifreNotu, 2);

        FlowLayoutPanel yönetimDüğmeSatırı = new FlowLayoutPanel();
        yönetimDüğmeSatırı.AutoSize = true;
        yönetimDüğmeSatırı.WrapContents = false;
        yönetimDüğmeSatırı.Margin = new Padding(0, 6, 0, 0);
        yönetimDüğmeSatırı.Controls.Add(yönetimEkleDüğmesi);
        yönetimDüğmeSatırı.Controls.Add(yönetimGüncelleDüğmesi);
        yönetimDüğmeSatırı.Controls.Add(yönetimSilDüğmesi);
        yönetimDüğmeSatırı.Controls.Add(yönetimTemizleDüğmesi);

        FlowLayoutPanel kullanıcıFormİçerik = new FlowLayoutPanel();
        kullanıcıFormİçerik.Dock = DockStyle.Fill;
        kullanıcıFormİçerik.FlowDirection = FlowDirection.TopDown;
        kullanıcıFormİçerik.WrapContents = false;
        kullanıcıFormİçerik.Controls.Add(kullanıcıFormTablosu);
        kullanıcıFormİçerik.Controls.Add(yönetimDüğmeSatırı);
        kullanıcıFormİçerik.Controls.Add(yönetimMesajEtiketi);

        GroupBox kullanıcıİşlemKutusu = new GroupBox();
        kullanıcıİşlemKutusu.Text = "Kullanıcı ekle / düzenle";
        kullanıcıİşlemKutusu.Dock = DockStyle.Bottom;
        kullanıcıİşlemKutusu.Height = 205;
        kullanıcıİşlemKutusu.Padding = new Padding(12, 6, 12, 6);
        kullanıcıİşlemKutusu.Controls.Add(kullanıcıFormİçerik);

        Panel kullanıcıAltBoşluk = new Panel();
        kullanıcıAltBoşluk.Dock = DockStyle.Bottom;
        kullanıcıAltBoşluk.Height = 10;

        TabPage kullanıcıSekmesi = new TabPage("Kullanıcılar");
        kullanıcıSekmesi.BackColor = Color.White;
        kullanıcıSekmesi.Padding = new Padding(14);
        kullanıcıSekmesi.Controls.Add(kullanıcıTablosu);
        kullanıcıSekmesi.Controls.Add(kullanıcıAltBoşluk);
        kullanıcıSekmesi.Controls.Add(kullanıcıİşlemKutusu);
        kullanıcıSekmesi.Controls.Add(kullanıcıÜstBar);

        // Sekme 3: Rapor şablonları
        DataGridView şablonTablosu = new DataGridView();
        şablonTablosu.AccessibleName = "Mevcut rapor şablonları";
        şablonTablosu.Dock = DockStyle.Fill;
        şablonTablosu.ReadOnly = true;
        şablonTablosu.AllowUserToAddRows = false;
        şablonTablosu.AllowUserToDeleteRows = false;
        şablonTablosu.RowHeadersVisible = false;
        şablonTablosu.BackgroundColor = Color.White;
        şablonTablosu.BorderStyle = BorderStyle.FixedSingle;
        şablonTablosu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        şablonTablosu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        şablonTablosu.Columns.Add("ad", "Şablon adı");
        şablonTablosu.Columns.Add("adet", "Sütun sayısı");
        şablonTablosu.Columns.Add("sütunlar", "Sütunlar");
        şablonTablosu.Columns[0].FillWeight = 28;
        şablonTablosu.Columns[1].FillWeight = 18;
        şablonTablosu.Columns[2].FillWeight = 54;

        foreach (ÖrnekŞablon şablon in RaporÖnizleme.Şablonlar)
        {
            string sütunListesi = string.Join(", ", şablon.Sütunlar);
            şablonTablosu.Rows.Add(şablon.Ad, şablon.Sütunlar.Length, sütunListesi);
        }

        TabPage şablonSekmesi = new TabPage("Rapor şablonları");
        şablonSekmesi.BackColor = Color.White;
        şablonSekmesi.Padding = new Padding(16);
        şablonSekmesi.Controls.Add(şablonTablosu);

        TabControl sekmeler = new TabControl();
        sekmeler.Dock = DockStyle.Fill;
        sekmeler.TabPages.Add(özetSekmesi);
        sekmeler.TabPages.Add(kullanıcıSekmesi);
        sekmeler.TabPages.Add(şablonSekmesi);

        Panel sayfa = new Panel();
        sayfa.Dock = DockStyle.Fill;
        sayfa.Padding = new Padding(32, 22, 28, 18);
        sayfa.BackColor = EkranDüzeni.ArkaPlanRengi;
        sayfa.Visible = false;
        sayfa.Controls.Add(sekmeler);
        sayfa.Controls.Add(başlıkAlanı);
        return sayfa;
    }

    private void GirişEkranınıGöster()
    {
        kullanıcıAdıKutusu.Clear();
        şifreKutusu.Clear();
        girişMesajı.Text = "";
        çalışmaKabuğu.Visible = false;
        kayıtSayfası.SayfaPaneli.Visible = false;
        girişSayfası.Visible = true;
        AcceptButton = girişDüğmesi;
        ActiveControl = kullanıcıAdıKutusu;
    }

    private async void GirişDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        kullanıcıAdıKutusu.Enabled = false;
        şifreKutusu.Enabled = false;
        girişDüğmesi.Enabled = false;
        kayıtEkranıDüğmesi.Enabled = false;
        şifremiUnuttumBağlantısı.Enabled = false;
        girişMesajı.ForeColor = EkranDüzeni.HataRengi;
        girişMesajı.Text = "MySQL üzerinden doğrulanıyor…";

        string? mesaj;
        try
        {
            mesaj = await oturum.GirişYap(kullanıcıAdıKutusu.Text, şifreKutusu.Text, kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        kullanıcıAdıKutusu.Enabled = true;
        şifreKutusu.Enabled = true;
        girişDüğmesi.Enabled = true;
        kayıtEkranıDüğmesi.Enabled = true;
        şifremiUnuttumBağlantısı.Enabled = true;
        şifreKutusu.Clear();

        if (mesaj == null)
        {
            AnaEkranıGöster();
            return;
        }

        girişMesajı.Text = mesaj;
        if (string.IsNullOrWhiteSpace(kullanıcıAdıKutusu.Text))
        {
            kullanıcıAdıKutusu.Focus();
        }
        else
        {
            şifreKutusu.Focus();
        }
    }

    private void ŞifremiUnuttumTıklandı(object? gönderen, LinkLabelLinkClickedEventArgs olay)
    {
        şifreKutusu.Clear();
        using ŞifreSıfırlamaFormu form = new ŞifreSıfırlamaFormu(şifreSıfırlama);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            girişMesajı.ForeColor = EkranDüzeni.BaşarıRengi;
            girişMesajı.Text = "Şifreniz güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
            şifreKutusu.Focus();
        }
    }

    private void KayıtEkranıDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        şifreKutusu.Clear();
        çalışmaKabuğu.Visible = false;
        girişSayfası.Visible = false;
        kayıtSayfası.SayfaPaneli.Visible = true;
        AcceptButton = kayıtSayfası.KayıtDüğmesi;
        ActiveControl = kayıtSayfası.KullanıcıAdıKutusu;
    }

    private void GirişeDönDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        kayıtSayfası.AlanlarıTemizle();
        GirişEkranınıGöster();
    }

    private async void KayıtDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        string kullanıcıAdı = kayıtSayfası.KullanıcıAdıKutusu.Text.Trim();
        kayıtSayfası.KontrolleriEtkinleştir(false);
        kayıtSayfası.MesajEtiketi.Text = "Kayıt yapılıyor…";

        string? mesaj;
        try
        {
            mesaj = await kayıtDenetleyicisi.KayıtOl(kullanıcıAdı, kayıtSayfası.EPostaKutusu.Text,
                kayıtSayfası.ŞifreKutusu.Text, kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        kayıtSayfası.KontrolleriEtkinleştir(true);
        if (mesaj != null)
        {
            kayıtSayfası.MesajEtiketi.Text = mesaj;
            return;
        }

        kayıtSayfası.AlanlarıTemizle();
        GirişEkranınıGöster();
        kullanıcıAdıKutusu.Text = kullanıcıAdı;
        girişMesajı.ForeColor = EkranDüzeni.BaşarıRengi;
        girişMesajı.Text = "Kayıt tamamlandı. Şifrenizle giriş yapabilirsiniz.";
        şifreKutusu.Focus();
    }

    private void AnaEkranıGöster()
    {
        Kullanıcı? kullanıcı = oturum.AktifKullanıcı;
        if (kullanıcı == null)
        {
            GirişEkranınıGöster();
            return;
        }

        string rol = "Normal kullanıcı";
        if (oturum.YöneticiMi())
        {
            rol = "Yönetici";
        }

        solMenüKullanıcıAdı.Text = kullanıcı.KullanıcıAdı;
        solMenüRol.Text = rol;
        menüYönetimDüğmesi.Visible = oturum.YöneticiMi();
        anaBaşlıkEtiketi.Text = "Hoş geldiniz, " + kullanıcı.KullanıcıAdı;

        İçSayfayıGöster(anaSayfa, menüAnaSayfaDüğmesi, null, raporDüğmesi);
    }

    private void MenüAnaSayfaTıklandı(object? gönderen, EventArgs olay)
    {
        AnaEkranıGöster();
    }

    private async void TablolarDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        if (oturum.AktifKullanıcı == null)
        {
            GirişEkranınıGöster();
            return;
        }

        İçSayfayıGöster(tabloSayfası.SayfaPaneli, menüTablolarDüğmesi, null, tabloSayfası.TabloSeçimKutusu);
        await tabloSayfası.VerileriYükle();
    }

    private async void RaporDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        if (oturum.AktifKullanıcı == null)
        {
            GirişEkranınıGöster();
            return;
        }

        ÖrnekKaynak[]? güncelKaynaklar = null;
        try
        {
            güncelKaynaklar = await tabloDenetleyicisi.RaporKaynaklarınıGetir(kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        raporSayfası.KaynaklarıYükle(güncelKaynaklar);
        İçSayfayıGöster(raporSayfası.SayfaPaneli, menüRaporDüğmesi, raporSayfası.ÖnizlemeDüğmesi, raporSayfası.KaynakKutusu);
    }

    private async void YönetimDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        if (oturum.YöneticiMi() && oturum.AktifKullanıcı != null)
        {
            İçSayfayıGöster(yönetimSayfası, menüYönetimDüğmesi, null, menüYönetimDüğmesi);
            await KullanıcıListesiniYükle();
        }
    }

    private async void KullanıcılarıYenileTıklandı(object? gönderen, EventArgs olay)
    {
        await KullanıcıListesiniYükle();
    }

    private async Task KullanıcıListesiniYükle()
    {
        if (!oturum.YöneticiMi())
        {
            return;
        }

        YönetimKontrolleriniEtkinleştir(false);
        kullanıcıListesiDurumu.Text = "Kullanıcılar yükleniyor…";

        List<KullanıcıÖzeti>? liste;
        try
        {
            liste = await oturum.KullanıcılarıGetir(kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        YönetimKontrolleriniEtkinleştir(true);
        kullanıcıTablosuYükleniyor = true;
        kullanıcıTablosu.Rows.Clear();
        kullanıcıListesi.Clear();
        YönetimFormunuTemizle();

        if (liste == null)
        {
            kullanıcıTablosuYükleniyor = false;
            kullanıcıListesiDurumu.Text = "Kullanıcı listesi alınamadı.";
            yöneticiKullanıcıSayısıEtiketi.Text = "Kayıtlı kullanıcılar: -";
            return;
        }

        kullanıcıListesi = liste;
        foreach (KullanıcıÖzeti kayıt in kullanıcıListesi)
        {
            string rolMetni = kayıt.Rol == KullanıcıRolü.Yönetici ? "Yönetici" : "Kullanıcı";
            string durumMetni = kayıt.AktifMi ? "Aktif" : "Pasif";
            string tarihMetni = kayıt.KayıtTarihi.ToString("dd.MM.yyyy HH:mm");
            kullanıcıTablosu.Rows.Add(kayıt.Kimlik, kayıt.KullanıcıAdı, kayıt.EPosta, rolMetni, durumMetni, tarihMetni);
        }

        kullanıcıTablosu.ClearSelection();
        kullanıcıTablosuYükleniyor = false;
        kullanıcıListesiDurumu.Text = "Toplam " + kullanıcıListesi.Count + " kayıtlı kullanıcı";
        yöneticiKullanıcıSayısıEtiketi.Text = "Kayıtlı kullanıcılar: " + kullanıcıListesi.Count;
    }

    private void KullanıcıTablosuSeçimiDeğişti(object? gönderen, EventArgs olay)
    {
        if (kullanıcıTablosuYükleniyor || kullanıcıTablosu.SelectedRows.Count == 0)
        {
            return;
        }

        int sıra = kullanıcıTablosu.SelectedRows[0].Index;
        if (sıra < 0 || sıra >= kullanıcıListesi.Count)
        {
            return;
        }

        KullanıcıÖzeti kayıt = kullanıcıListesi[sıra];
        seçiliKullanıcıKimliği = kayıt.Kimlik;
        yönetimKullanıcıAdıKutusu.Text = kayıt.KullanıcıAdı;
        yönetimEPostaKutusu.Text = kayıt.EPosta;
        yönetimŞifreKutusu.Clear();
        yönetimRolKutusu.SelectedIndex = kayıt.Rol == KullanıcıRolü.Yönetici ? 1 : 0;
        yönetimAktifKutusu.Checked = kayıt.AktifMi;
        yönetimMesajEtiketi.Text = "";
    }

    private async void YönetimKullanıcıEkleTıklandı(object? gönderen, EventArgs olay)
    {
        KullanıcıRolü rol = yönetimRolKutusu.SelectedIndex == 1 ? KullanıcıRolü.Yönetici : KullanıcıRolü.Kullanıcı;
        YönetimKontrolleriniEtkinleştir(false);

        string? hata;
        try
        {
            hata = await oturum.YöneticiKullanıcıEkle(
                yönetimKullanıcıAdıKutusu.Text,
                yönetimEPostaKutusu.Text,
                yönetimŞifreKutusu.Text,
                rol,
                yönetimAktifKutusu.Checked,
                kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        YönetimKontrolleriniEtkinleştir(true);
        if (hata != null)
        {
            YönetimMesajGöster(hata, true);
            return;
        }

        await KullanıcıListesiniYükle();
        YönetimMesajGöster("Kullanıcı eklendi.", false);
    }

    private async void YönetimKullanıcıGüncelleTıklandı(object? gönderen, EventArgs olay)
    {
        if (seçiliKullanıcıKimliği == null)
        {
            YönetimMesajGöster("Güncellemek için tablodan bir kullanıcı seçin.", true);
            return;
        }

        KullanıcıRolü rol = yönetimRolKutusu.SelectedIndex == 1 ? KullanıcıRolü.Yönetici : KullanıcıRolü.Kullanıcı;
        YönetimKontrolleriniEtkinleştir(false);

        string? hata;
        try
        {
            hata = await oturum.YöneticiKullanıcıGüncelle(
                seçiliKullanıcıKimliği.Value,
                yönetimKullanıcıAdıKutusu.Text,
                yönetimEPostaKutusu.Text,
                yönetimŞifreKutusu.Text,
                rol,
                yönetimAktifKutusu.Checked,
                kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        YönetimKontrolleriniEtkinleştir(true);
        if (hata != null)
        {
            YönetimMesajGöster(hata, true);
            return;
        }

        await KullanıcıListesiniYükle();
        YönetimMesajGöster("Kullanıcı güncellendi.", false);
    }

    private async void YönetimKullanıcıSilTıklandı(object? gönderen, EventArgs olay)
    {
        if (seçiliKullanıcıKimliği == null)
        {
            YönetimMesajGöster("Silmek için tablodan bir kullanıcı seçin.", true);
            return;
        }

        DialogResult onay = MessageBox.Show(
            "\"" + yönetimKullanıcıAdıKutusu.Text + "\" kullanıcısını silmek istiyor musunuz?",
            "Kullanıcı sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        YönetimKontrolleriniEtkinleştir(false);
        string? hata;
        try
        {
            hata = await oturum.YöneticiKullanıcıSil(seçiliKullanıcıKimliği.Value, kapanışİptali.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (IsDisposed || kapanışİptali.IsCancellationRequested)
        {
            return;
        }

        YönetimKontrolleriniEtkinleştir(true);
        if (hata != null)
        {
            YönetimMesajGöster(hata, true);
            return;
        }

        await KullanıcıListesiniYükle();
        YönetimMesajGöster("Kullanıcı silindi.", false);
    }

    private void YönetimKullanıcıTemizleTıklandı(object? gönderen, EventArgs olay)
    {
        kullanıcıTablosuYükleniyor = true;
        kullanıcıTablosu.ClearSelection();
        kullanıcıTablosuYükleniyor = false;
        YönetimFormunuTemizle();
        yönetimMesajEtiketi.Text = "";
    }

    private void YönetimFormunuTemizle()
    {
        seçiliKullanıcıKimliği = null;
        yönetimKullanıcıAdıKutusu.Clear();
        yönetimEPostaKutusu.Clear();
        yönetimŞifreKutusu.Clear();
        yönetimRolKutusu.SelectedIndex = 0;
        yönetimAktifKutusu.Checked = true;
    }

    private void YönetimKontrolleriniEtkinleştir(bool etkin)
    {
        kullanıcıYenileDüğmesi.Enabled = etkin;
        yönetimEkleDüğmesi.Enabled = etkin;
        yönetimGüncelleDüğmesi.Enabled = etkin;
        yönetimSilDüğmesi.Enabled = etkin;
        yönetimTemizleDüğmesi.Enabled = etkin;
    }

    private void YönetimMesajGöster(string mesaj, bool hata)
    {
        yönetimMesajEtiketi.ForeColor = hata ? EkranDüzeni.HataRengi : EkranDüzeni.BaşarıRengi;
        yönetimMesajEtiketi.Text = mesaj;
    }

    private void GeriDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        AnaEkranıGöster();
    }

    private void OturumuKapatDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        oturum.OturumuKapat();
        kullanıcıTablosu.Rows.Clear();
        kullanıcıListesi.Clear();
        YönetimFormunuTemizle();
        GirişEkranınıGöster();
    }

    private void İçSayfayıGöster(Panel sayfa, Button aktifMenüDüğmesi, Button? varsayılanDüğme, Control ilkKontrol)
    {
        girişSayfası.Visible = false;
        kayıtSayfası.SayfaPaneli.Visible = false;
        çalışmaKabuğu.Visible = true;

        AcceptButton = null;
        if (açıkİçSayfa != null)
        {
            açıkİçSayfa.Visible = false;
        }

        açıkİçSayfa = sayfa;
        açıkİçSayfa.Visible = true;
        MenüSeçiminiGüncelle(aktifMenüDüğmesi);
        AcceptButton = varsayılanDüğme;
        ActiveControl = ilkKontrol;
    }

    private void MenüSeçiminiGüncelle(Button seçiliDüğme)
    {
        Button[] menüDüğmeleri = new Button[] { menüAnaSayfaDüğmesi, menüTablolarDüğmesi, menüRaporDüğmesi, menüYönetimDüğmesi };
        foreach (Button düğme in menüDüğmeleri)
        {
            if (düğme == seçiliDüğme)
            {
                düğme.BackColor = EkranDüzeni.AktifMenüRengi;
                düğme.ForeColor = EkranDüzeni.VurguRengi;
                düğme.Font = aktifMenüYazıTipi;
            }
            else
            {
                düğme.BackColor = Color.White;
                düğme.ForeColor = EkranDüzeni.MetinRengi;
                düğme.Font = normalMenüYazıTipi;
            }
        }
    }

    private static Label KüçükEtiket(string metin)
    {
        Label etiket = new Label();
        etiket.Text = metin;
        etiket.AutoSize = true;
        etiket.Margin = new Padding(0, 6, 6, 4);
        return etiket;
    }

    private static Button KüçükDüğme(string metin, EventHandler tıklama, bool birincil = false)
    {
        Button düğme = EkranDüzeni.DüğmeOluştur(metin, tıklama, birincil);
        düğme.MinimumSize = new Size(92, 30);
        düğme.Margin = new Padding(0, 2, 8, 2);
        return düğme;
    }

    protected override void OnFormClosing(FormClosingEventArgs olay)
    {
        base.OnFormClosing(olay);
        if (!olay.Cancel)
        {
            kapanışİptali.Cancel();
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs olay)
    {
        kapanışİptali.Dispose();
        normalMenüYazıTipi.Dispose();
        aktifMenüYazıTipi.Dispose();
        base.OnFormClosed(olay);
    }
}
