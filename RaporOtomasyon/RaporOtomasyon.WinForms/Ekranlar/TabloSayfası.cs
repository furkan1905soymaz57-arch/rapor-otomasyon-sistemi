using System.Globalization;
using RaporOtomasyon.Denetleyiciler;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Ekranlar;

internal class TabloSayfası
{
    private readonly TabloDenetleyicisi tabloDenetleyicisi;
    private readonly CancellationToken iptalBelirteci;

    private readonly ComboBox tabloSeçimKutusu;
    private readonly TextBox tabloAdıKutusu;
    private readonly Button tabloEkleDüğmesi;
    private readonly Button tabloGüncelleDüğmesi;
    private readonly Button tabloSilDüğmesi;
    private readonly Button yenileDüğmesi;

    private readonly DataGridView satırTablosu;
    private readonly DateTimePicker tarihSeçici;
    private readonly TextBox firmaKutusu;
    private readonly TextBox ürünKutusu;
    private readonly TextBox adetKutusu;
    private readonly TextBox tutarKutusu;
    private readonly Button satırEkleDüğmesi;
    private readonly Button satırGüncelleDüğmesi;
    private readonly Button satırSilDüğmesi;
    private readonly Button temizleDüğmesi;
    private readonly Label mesajEtiketi;

    private List<TabloBilgisi> tablolar = new List<TabloBilgisi>();
    private List<TabloSatırı> satırlar = new List<TabloSatırı>();
    private int? seçiliSatırKimliği;
    private bool listeYükleniyor;

    public Panel SayfaPaneli { get; }
    public ComboBox TabloSeçimKutusu => tabloSeçimKutusu;

    public TabloSayfası(TabloDenetleyicisi tabloDenetleyicisi, CancellationToken iptalBelirteci)
    {
        this.tabloDenetleyicisi = tabloDenetleyicisi;
        this.iptalBelirteci = iptalBelirteci;

        Label başlık = EkranDüzeni.EtiketOluştur("Tablolarım");
        başlık.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        başlık.Margin = new Padding(0, 0, 0, 2);

        Label açıklama = EkranDüzeni.EtiketOluştur("Tablo oluşturun, seçili tabloya satır ekleyin, güncelleyin veya silin.");
        açıklama.ForeColor = EkranDüzeni.SolukMetinRengi;
        açıklama.Margin = new Padding(0, 0, 0, 10);

        FlowLayoutPanel başlıkPaneli = new FlowLayoutPanel();
        başlıkPaneli.Dock = DockStyle.Top;
        başlıkPaneli.FlowDirection = FlowDirection.TopDown;
        başlıkPaneli.WrapContents = false;
        başlıkPaneli.AutoSize = true;
        başlıkPaneli.Controls.Add(başlık);
        başlıkPaneli.Controls.Add(açıklama);

        // Üst: Tablo işlemleri kutusu
        tabloSeçimKutusu = new ComboBox();
        tabloSeçimKutusu.AccessibleName = "Seçili tablo";
        tabloSeçimKutusu.DropDownStyle = ComboBoxStyle.DropDownList;
        tabloSeçimKutusu.Width = 195;
        tabloSeçimKutusu.Margin = new Padding(0, 3, 18, 3);
        tabloSeçimKutusu.SelectedIndexChanged += TabloSeçimiDeğişti;

        tabloAdıKutusu = new TextBox();
        tabloAdıKutusu.AccessibleName = "Tablo adı";
        tabloAdıKutusu.Width = 200;
        tabloAdıKutusu.MaxLength = TabloBilgisi.AdSınırı;
        tabloAdıKutusu.Margin = new Padding(0, 3, 0, 3);

        FlowLayoutPanel tabloGirişSatırı = new FlowLayoutPanel();
        tabloGirişSatırı.AutoSize = true;
        tabloGirişSatırı.WrapContents = false;
        tabloGirişSatırı.Margin = new Padding(0, 2, 0, 6);
        tabloGirişSatırı.Controls.Add(KüçükEtiket("Tablo:"));
        tabloGirişSatırı.Controls.Add(tabloSeçimKutusu);
        tabloGirişSatırı.Controls.Add(KüçükEtiket("Tablo adı:"));
        tabloGirişSatırı.Controls.Add(tabloAdıKutusu);

        tabloEkleDüğmesi = KüçükDüğme("Tablo ekle", TabloEkleTıklandı, true);
        tabloGüncelleDüğmesi = KüçükDüğme("Adını güncelle", TabloGüncelleTıklandı);
        tabloSilDüğmesi = KüçükDüğme("Tabloyu sil", TabloSilTıklandı);
        tabloSilDüğmesi.ForeColor = EkranDüzeni.HataRengi;
        yenileDüğmesi = KüçükDüğme("Yenile", YenileTıklandı);

        FlowLayoutPanel tabloDüğmeSatırı = new FlowLayoutPanel();
        tabloDüğmeSatırı.AutoSize = true;
        tabloDüğmeSatırı.WrapContents = false;
        tabloDüğmeSatırı.Margin = new Padding(0);
        tabloDüğmeSatırı.Controls.Add(tabloEkleDüğmesi);
        tabloDüğmeSatırı.Controls.Add(tabloGüncelleDüğmesi);
        tabloDüğmeSatırı.Controls.Add(tabloSilDüğmesi);
        tabloDüğmeSatırı.Controls.Add(yenileDüğmesi);

        FlowLayoutPanel tabloKutusuİçerik = new FlowLayoutPanel();
        tabloKutusuİçerik.Dock = DockStyle.Fill;
        tabloKutusuİçerik.FlowDirection = FlowDirection.TopDown;
        tabloKutusuİçerik.WrapContents = false;
        tabloKutusuİçerik.Controls.Add(tabloGirişSatırı);
        tabloKutusuİçerik.Controls.Add(tabloDüğmeSatırı);

        GroupBox tabloKutusu = new GroupBox();
        tabloKutusu.Text = "Tablo işlemleri";
        tabloKutusu.Dock = DockStyle.Top;
        tabloKutusu.Height = 108;
        tabloKutusu.Padding = new Padding(12, 6, 12, 6);
        tabloKutusu.Controls.Add(tabloKutusuİçerik);

        Panel üstBoşluk = new Panel();
        üstBoşluk.Dock = DockStyle.Top;
        üstBoşluk.Height = 10;

        // Alt: Satır ekle / güncelle / sil kutusu
        tarihSeçici = new DateTimePicker();
        tarihSeçici.AccessibleName = "İşlem tarihi";
        tarihSeçici.Format = DateTimePickerFormat.Custom;
        tarihSeçici.CustomFormat = "dd.MM.yyyy";
        tarihSeçici.Width = 175;

        firmaKutusu = new TextBox();
        firmaKutusu.AccessibleName = "Firma";
        firmaKutusu.Width = 195;
        firmaKutusu.MaxLength = TabloSatırı.FirmaSınırı;

        ürünKutusu = new TextBox();
        ürünKutusu.AccessibleName = "Ürün";
        ürünKutusu.Width = 175;
        ürünKutusu.MaxLength = TabloSatırı.ÜrünSınırı;

        adetKutusu = new TextBox();
        adetKutusu.AccessibleName = "Adet";
        adetKutusu.Width = 195;
        adetKutusu.MaxLength = 9;

        tutarKutusu = new TextBox();
        tutarKutusu.AccessibleName = "Toplam (TL)";
        tutarKutusu.Width = 175;
        tutarKutusu.MaxLength = 15;

        mesajEtiketi = EkranDüzeni.EtiketOluştur("");
        mesajEtiketi.Font = new Font("Segoe UI", 9.5f);
        mesajEtiketi.MaximumSize = new Size(300, 0);
        mesajEtiketi.Margin = new Padding(0, 5, 0, 0);

        TableLayoutPanel satırGirişTablosu = new TableLayoutPanel();
        satırGirişTablosu.AutoSize = true;
        satırGirişTablosu.ColumnCount = 4;
        satırGirişTablosu.RowCount = 3;
        satırGirişTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
        satırGirişTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195));
        satırGirişTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));
        satırGirişTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        satırGirişTablosu.Controls.Add(KüçükEtiket("Tarih:"), 0, 0);
        satırGirişTablosu.Controls.Add(tarihSeçici, 1, 0);
        satırGirişTablosu.Controls.Add(KüçükEtiket("Firma:"), 2, 0);
        satırGirişTablosu.Controls.Add(firmaKutusu, 3, 0);
        satırGirişTablosu.Controls.Add(KüçükEtiket("Ürün:"), 0, 1);
        satırGirişTablosu.Controls.Add(ürünKutusu, 1, 1);
        satırGirişTablosu.Controls.Add(KüçükEtiket("Adet:"), 2, 1);
        satırGirişTablosu.Controls.Add(adetKutusu, 3, 1);
        satırGirişTablosu.Controls.Add(KüçükEtiket("Toplam (TL):"), 0, 2);
        satırGirişTablosu.Controls.Add(tutarKutusu, 1, 2);
        satırGirişTablosu.Controls.Add(mesajEtiketi, 2, 2);
        satırGirişTablosu.SetColumnSpan(mesajEtiketi, 2);

        satırEkleDüğmesi = KüçükDüğme("Satır ekle", SatırEkleTıklandı, true);
        satırGüncelleDüğmesi = KüçükDüğme("Satır güncelle", SatırGüncelleTıklandı);
        satırSilDüğmesi = KüçükDüğme("Satır sil", SatırSilTıklandı);
        satırSilDüğmesi.ForeColor = EkranDüzeni.HataRengi;
        temizleDüğmesi = KüçükDüğme("Temizle", TemizleTıklandı);

        FlowLayoutPanel satırDüğmeSatırı = new FlowLayoutPanel();
        satırDüğmeSatırı.AutoSize = true;
        satırDüğmeSatırı.WrapContents = false;
        satırDüğmeSatırı.Margin = new Padding(0, 6, 0, 0);
        satırDüğmeSatırı.Controls.Add(satırEkleDüğmesi);
        satırDüğmeSatırı.Controls.Add(satırGüncelleDüğmesi);
        satırDüğmeSatırı.Controls.Add(satırSilDüğmesi);
        satırDüğmeSatırı.Controls.Add(temizleDüğmesi);

        FlowLayoutPanel satırKutusuİçerik = new FlowLayoutPanel();
        satırKutusuİçerik.Dock = DockStyle.Fill;
        satırKutusuİçerik.FlowDirection = FlowDirection.TopDown;
        satırKutusuİçerik.WrapContents = false;
        satırKutusuİçerik.Controls.Add(satırGirişTablosu);
        satırKutusuİçerik.Controls.Add(satırDüğmeSatırı);

        GroupBox satırKutusu = new GroupBox();
        satırKutusu.Text = "Satır ekle / düzenle";
        satırKutusu.Dock = DockStyle.Bottom;
        satırKutusu.Height = 186;
        satırKutusu.Padding = new Padding(12, 6, 12, 6);
        satırKutusu.Controls.Add(satırKutusuİçerik);

        Panel altBoşluk = new Panel();
        altBoşluk.Dock = DockStyle.Bottom;
        altBoşluk.Height = 10;

        // Orta: Satır tablosu
        satırTablosu = new DataGridView();
        satırTablosu.AccessibleName = "Tablo kayıtları";
        satırTablosu.Dock = DockStyle.Fill;
        satırTablosu.ReadOnly = true;
        satırTablosu.AllowUserToAddRows = false;
        satırTablosu.AllowUserToDeleteRows = false;
        satırTablosu.MultiSelect = false;
        satırTablosu.RowHeadersVisible = false;
        satırTablosu.BackgroundColor = Color.White;
        satırTablosu.BorderStyle = BorderStyle.FixedSingle;
        satırTablosu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        satırTablosu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        satırTablosu.Columns.Add("id", "No");
        satırTablosu.Columns.Add("tarih", "İşlem tarihi");
        satırTablosu.Columns.Add("firma", "Firma");
        satırTablosu.Columns.Add("urun", "Ürün");
        satırTablosu.Columns.Add("adet", "Adet");
        satırTablosu.Columns.Add("tutar", "Toplam (TL)");
        satırTablosu.Columns[0].FillWeight = 8;
        satırTablosu.Columns[1].FillWeight = 16;
        satırTablosu.Columns[2].FillWeight = 24;
        satırTablosu.Columns[3].FillWeight = 24;
        satırTablosu.Columns[4].FillWeight = 11;
        satırTablosu.Columns[5].FillWeight = 17;
        satırTablosu.SelectionChanged += SatırSeçimiDeğişti;

        SayfaPaneli = new Panel();
        SayfaPaneli.Dock = DockStyle.Fill;
        SayfaPaneli.Padding = new Padding(32, 22, 28, 18);
        SayfaPaneli.BackColor = EkranDüzeni.ArkaPlanRengi;
        SayfaPaneli.Visible = false;
        SayfaPaneli.Controls.Add(satırTablosu);
        SayfaPaneli.Controls.Add(altBoşluk);
        SayfaPaneli.Controls.Add(satırKutusu);
        SayfaPaneli.Controls.Add(üstBoşluk);
        SayfaPaneli.Controls.Add(tabloKutusu);
        SayfaPaneli.Controls.Add(başlıkPaneli);
    }

    public async Task VerileriYükle(int? seçilecekTabloKimliği = null)
    {
        KontrolleriEtkinleştir(false);
        MesajGöster("Tablolar yükleniyor…", false);

        List<TabloBilgisi>? gelenTablolar;
        try
        {
            gelenTablolar = await tabloDenetleyicisi.TablolarıGetir(iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        listeYükleniyor = true;
        tabloSeçimKutusu.Items.Clear();
        tablolar.Clear();
        satırTablosu.Rows.Clear();
        satırlar.Clear();
        SatırAlanlarınıTemizle();

        if (gelenTablolar == null)
        {
            listeYükleniyor = false;
            tabloAdıKutusu.Clear();
            MesajGöster("Tablolar alınamadı. database/04-yonetim-ve-tablolar.sql dosyasını MySQL'de çalıştırın.", true);
            return;
        }

        tablolar = gelenTablolar;
        int seçiliSıra = -1;
        for (int i = 0; i < tablolar.Count; i++)
        {
            tabloSeçimKutusu.Items.Add(tablolar[i]);
            if (seçilecekTabloKimliği != null && tablolar[i].Kimlik == seçilecekTabloKimliği.Value)
            {
                seçiliSıra = i;
            }
        }

        if (tablolar.Count > 0)
        {
            if (seçiliSıra == -1)
            {
                seçiliSıra = 0;
            }

            tabloSeçimKutusu.SelectedIndex = seçiliSıra;
            tabloAdıKutusu.Text = tablolar[seçiliSıra].Ad;
        }
        else
        {
            tabloAdıKutusu.Clear();
            MesajGöster("Henüz tablo yok. Yukarıdan yeni tablo ekleyebilirsiniz.", false);
        }

        listeYükleniyor = false;

        if (tablolar.Count > 0)
        {
            await SatırlarıYükle();
        }
    }

    private async Task SatırlarıYükle()
    {
        TabloBilgisi? seçiliTablo = SeçiliTabloyuAl();
        if (seçiliTablo == null)
        {
            satırTablosu.Rows.Clear();
            satırlar.Clear();
            SatırAlanlarınıTemizle();
            return;
        }

        List<TabloSatırı>? gelenSatırlar;
        try
        {
            gelenSatırlar = await tabloDenetleyicisi.SatırlarıGetir(seçiliTablo.Kimlik, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        listeYükleniyor = true;
        satırTablosu.Rows.Clear();
        satırlar.Clear();
        SatırAlanlarınıTemizle();

        if (gelenSatırlar == null)
        {
            listeYükleniyor = false;
            MesajGöster("Tablo kayıtları alınamadı.", true);
            return;
        }

        satırlar = gelenSatırlar;
        foreach (TabloSatırı satır in satırlar)
        {
            satırTablosu.Rows.Add(
                satır.Kimlik,
                satır.İşlemTarihi.ToString("dd.MM.yyyy"),
                satır.Firma,
                satır.Ürün,
                satır.Adet,
                satır.ToplamTutar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR")));
        }

        satırTablosu.ClearSelection();
        listeYükleniyor = false;
        MesajGöster(seçiliTablo.Ad + " · " + satırlar.Count + " kayıt", false);
    }

    private async void TabloSeçimiDeğişti(object? gönderen, EventArgs olay)
    {
        if (listeYükleniyor)
        {
            return;
        }

        TabloBilgisi? seçili = SeçiliTabloyuAl();
        if (seçili != null)
        {
            tabloAdıKutusu.Text = seçili.Ad;
            await SatırlarıYükle();
        }
    }

    private void SatırSeçimiDeğişti(object? gönderen, EventArgs olay)
    {
        if (listeYükleniyor || satırTablosu.SelectedRows.Count == 0)
        {
            return;
        }

        int sıra = satırTablosu.SelectedRows[0].Index;
        if (sıra < 0 || sıra >= satırlar.Count)
        {
            return;
        }

        TabloSatırı satır = satırlar[sıra];
        seçiliSatırKimliği = satır.Kimlik;
        tarihSeçici.Value = satır.İşlemTarihi;
        firmaKutusu.Text = satır.Firma;
        ürünKutusu.Text = satır.Ürün;
        adetKutusu.Text = satır.Adet.ToString();
        tutarKutusu.Text = satır.ToplamTutar.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR"));
    }

    private async void TabloEkleTıklandı(object? gönderen, EventArgs olay)
    {
        string yeniAd = tabloAdıKutusu.Text.Trim();
        KontrolleriEtkinleştir(false);
        string? hata;
        try
        {
            hata = await tabloDenetleyicisi.TabloEkle(yeniAd, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        await VerileriYükle();
        for (int i = 0; i < tablolar.Count; i++)
        {
            if (string.Equals(tablolar[i].Ad, yeniAd, StringComparison.OrdinalIgnoreCase))
            {
                tabloSeçimKutusu.SelectedIndex = i;
                break;
            }
        }

        MesajGöster("Tablo eklendi.", false, true);
    }

    private async void TabloGüncelleTıklandı(object? gönderen, EventArgs olay)
    {
        TabloBilgisi? seçili = SeçiliTabloyuAl();
        if (seçili == null)
        {
            MesajGöster("Güncellemek için bir tablo seçin.", true);
            return;
        }

        KontrolleriEtkinleştir(false);
        string? hata;
        try
        {
            hata = await tabloDenetleyicisi.TabloGüncelle(seçili.Kimlik, tabloAdıKutusu.Text, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        await VerileriYükle(seçili.Kimlik);
        MesajGöster("Tablo adı güncellendi.", false, true);
    }

    private async void TabloSilTıklandı(object? gönderen, EventArgs olay)
    {
        TabloBilgisi? seçili = SeçiliTabloyuAl();
        if (seçili == null)
        {
            MesajGöster("Silmek için bir tablo seçin.", true);
            return;
        }

        DialogResult onay = MessageBox.Show(
            "\"" + seçili.Ad + "\" tablosu ve içindeki tüm satırlar silinecek. Devam etmek istiyor musunuz?",
            "Tablo sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        KontrolleriEtkinleştir(false);
        string? hata;
        try
        {
            hata = await tabloDenetleyicisi.TabloSil(seçili.Kimlik, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        await VerileriYükle();
        MesajGöster("Tablo silindi.", false, true);
    }

    private async void YenileTıklandı(object? gönderen, EventArgs olay)
    {
        TabloBilgisi? seçili = SeçiliTabloyuAl();
        await VerileriYükle(seçili?.Kimlik);
    }

    private async void SatırEkleTıklandı(object? gönderen, EventArgs olay)
    {
        TabloBilgisi? seçili = SeçiliTabloyuAl();
        if (seçili == null)
        {
            MesajGöster("Önce bir tablo seçin veya oluşturun.", true);
            return;
        }

        if (!SayısalAlanlarıOku(out int adet, out decimal tutar))
        {
            return;
        }

        KontrolleriEtkinleştir(false);
        string? hata;
        try
        {
            hata = await tabloDenetleyicisi.SatırEkle(
                seçili.Kimlik, tarihSeçici.Value.Date, firmaKutusu.Text, ürünKutusu.Text, adet, tutar, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        await SatırlarıYükle();
        MesajGöster("Satır eklendi.", false, true);
    }

    private async void SatırGüncelleTıklandı(object? gönderen, EventArgs olay)
    {
        if (seçiliSatırKimliği == null)
        {
            MesajGöster("Güncellemek için tablodan bir satır seçin.", true);
            return;
        }

        if (!SayısalAlanlarıOku(out int adet, out decimal tutar))
        {
            return;
        }

        KontrolleriEtkinleştir(false);
        string? hata;
        try
        {
            hata = await tabloDenetleyicisi.SatırGüncelle(
                seçiliSatırKimliği.Value, tarihSeçici.Value.Date, firmaKutusu.Text, ürünKutusu.Text, adet, tutar, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        await SatırlarıYükle();
        MesajGöster("Satır güncellendi.", false, true);
    }

    private async void SatırSilTıklandı(object? gönderen, EventArgs olay)
    {
        if (seçiliSatırKimliği == null)
        {
            MesajGöster("Silmek için tablodan bir satır seçin.", true);
            return;
        }

        DialogResult onay = MessageBox.Show(
            "Seçili satırı silmek istiyor musunuz?",
            "Satır sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        KontrolleriEtkinleştir(false);
        string? hata;
        try
        {
            hata = await tabloDenetleyicisi.SatırSil(seçiliSatırKimliği.Value, iptalBelirteci);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (SayfaPaneli.IsDisposed || iptalBelirteci.IsCancellationRequested)
        {
            return;
        }

        KontrolleriEtkinleştir(true);
        if (hata != null)
        {
            MesajGöster(hata, true);
            return;
        }

        await SatırlarıYükle();
        MesajGöster("Satır silindi.", false, true);
    }

    private void TemizleTıklandı(object? gönderen, EventArgs olay)
    {
        listeYükleniyor = true;
        satırTablosu.ClearSelection();
        listeYükleniyor = false;
        SatırAlanlarınıTemizle();
        MesajGöster("", false);
    }

    private void SatırAlanlarınıTemizle()
    {
        seçiliSatırKimliği = null;
        tarihSeçici.Value = DateTime.Today;
        firmaKutusu.Clear();
        ürünKutusu.Clear();
        adetKutusu.Clear();
        tutarKutusu.Clear();
    }

    private bool SayısalAlanlarıOku(out int adet, out decimal tutar)
    {
        tutar = 0m;
        if (!int.TryParse(adetKutusu.Text.Trim(), out adet) || adet <= 0)
        {
            MesajGöster("Adet alanına 0'dan büyük bir tam sayı girin.", true);
            adetKutusu.Focus();
            return false;
        }

        if (!TutarOku(tutarKutusu.Text, out tutar) || tutar < 0)
        {
            MesajGöster("Toplam (TL) alanına geçerli bir sayı girin.", true);
            tutarKutusu.Focus();
            return false;
        }

        return true;
    }

    private static bool TutarOku(string metin, out decimal tutar)
    {
        metin = metin.Trim();
        if (metin.Contains(',') && !metin.Contains('.'))
        {
            return decimal.TryParse(metin, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out tutar);
        }

        if (metin.Contains('.') && !metin.Contains(','))
        {
            return decimal.TryParse(metin, NumberStyles.Number, CultureInfo.InvariantCulture, out tutar);
        }

        return decimal.TryParse(metin, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out tutar)
            || decimal.TryParse(metin, NumberStyles.Number, CultureInfo.InvariantCulture, out tutar);
    }

    private TabloBilgisi? SeçiliTabloyuAl()
    {
        int sıra = tabloSeçimKutusu.SelectedIndex;
        if (sıra < 0 || sıra >= tablolar.Count)
        {
            return null;
        }

        return tablolar[sıra];
    }

    private void KontrolleriEtkinleştir(bool etkin)
    {
        tabloSeçimKutusu.Enabled = etkin;
        tabloAdıKutusu.Enabled = etkin;
        tabloEkleDüğmesi.Enabled = etkin;
        tabloGüncelleDüğmesi.Enabled = etkin;
        tabloSilDüğmesi.Enabled = etkin;
        yenileDüğmesi.Enabled = etkin;
        satırEkleDüğmesi.Enabled = etkin;
        satırGüncelleDüğmesi.Enabled = etkin;
        satırSilDüğmesi.Enabled = etkin;
        temizleDüğmesi.Enabled = etkin;
    }

    private void MesajGöster(string metin, bool hata, bool başarı = false)
    {
        mesajEtiketi.Text = metin;
        if (hata)
        {
            mesajEtiketi.ForeColor = EkranDüzeni.HataRengi;
        }
        else if (başarı)
        {
            mesajEtiketi.ForeColor = EkranDüzeni.BaşarıRengi;
        }
        else
        {
            mesajEtiketi.ForeColor = EkranDüzeni.SolukMetinRengi;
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
}
