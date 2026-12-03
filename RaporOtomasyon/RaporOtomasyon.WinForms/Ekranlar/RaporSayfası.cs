using System.Data;
using System.Globalization;
using RaporOtomasyon.Modeller;
using RaporOtomasyon.Çıktılar;

namespace RaporOtomasyon.Ekranlar;

internal class RaporSayfası
{
    private readonly ComboBox şablonKutusu;
    private readonly TableLayoutPanel eşleştirmeTablosu;
    private readonly List<ComboBox> eşleştirmeKutuları = new List<ComboBox>();
    private readonly Label mesajEtiketi;
    private readonly DataGridView önizlemeTablosu;
    private readonly FlowLayoutPanel dışaAktarmaPaneli;
    private DataTable? önizlemeVerisi;
    private ÖrnekKaynak[] aktifKaynaklar = RaporÖnizleme.Kaynaklar;
    private bool seçimGüncelleniyor;

    public FlowLayoutPanel SayfaPaneli { get; }
    public ComboBox KaynakKutusu { get; }
    public Button ÖnizlemeDüğmesi { get; }

    public RaporSayfası(EventHandler geriDüğmesiTıklaması)
    {
        KaynakKutusu = SeçimKutusuOluştur("Veri kaynağı");
        şablonKutusu = SeçimKutusuOluştur("Rapor şablonu");
        foreach (ÖrnekŞablon şablon in RaporÖnizleme.Şablonlar)
        {
            şablonKutusu.Items.Add(şablon.Ad);
        }

        FlowLayoutPanel seçimPaneli = new FlowLayoutPanel();
        seçimPaneli.AutoSize = true;
        seçimPaneli.WrapContents = false;
        seçimPaneli.Margin = new Padding(0, 4, 0, 12);
        seçimPaneli.Controls.Add(SeçimAlanıOluştur("Veri kaynağı", KaynakKutusu));
        seçimPaneli.Controls.Add(SeçimAlanıOluştur("Rapor şablonu", şablonKutusu));

        eşleştirmeTablosu = new TableLayoutPanel();
        eşleştirmeTablosu.ColumnCount = 2;
        eşleştirmeTablosu.AutoSize = true;
        eşleştirmeTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        eşleştirmeTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        ÖnizlemeDüğmesi = EkranDüzeni.DüğmeOluştur("Önizle", ÖnizlemeDüğmesineTıklandı, true);
        Button geriDüğmesi = EkranDüzeni.DüğmeOluştur("Ana ekrana dön", geriDüğmesiTıklaması);
        FlowLayoutPanel düğmePaneli = EkranDüzeni.DüğmeSatırıOluştur(ÖnizlemeDüğmesi, geriDüğmesi);
        Button pdfDüğmesi = EkranDüzeni.DüğmeOluştur("PDF indir", PdfDüğmesiTıklandı);
        Button excelDüğmesi = EkranDüzeni.DüğmeOluştur("Excel indir", ExcelDüğmesiTıklandı);
        Button wordDüğmesi = EkranDüzeni.DüğmeOluştur("Word indir", WordDüğmesiTıklandı);
        dışaAktarmaPaneli = EkranDüzeni.DüğmeSatırıOluştur(pdfDüğmesi, excelDüğmesi, wordDüğmesi);
        dışaAktarmaPaneli.Visible = false;

        mesajEtiketi = EkranDüzeni.EtiketOluştur("");
        önizlemeTablosu = new DataGridView();
        önizlemeTablosu.AccessibleName = "Rapor önizleme tablosu";
        önizlemeTablosu.Size = new Size(640, 173);
        önizlemeTablosu.ReadOnly = true;
        önizlemeTablosu.AllowUserToAddRows = false;
        önizlemeTablosu.AllowUserToDeleteRows = false;
        önizlemeTablosu.RowHeadersVisible = false;
        önizlemeTablosu.BackgroundColor = Color.White;
        önizlemeTablosu.BorderStyle = BorderStyle.FixedSingle;
        önizlemeTablosu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        önizlemeTablosu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        önizlemeTablosu.Visible = false;
        önizlemeTablosu.CellFormatting += ÖnizlemeHücresiniBiçimlendir;
        önizlemeTablosu.Disposed += ÖnizlemeTablosuKapatıldı;

        SayfaPaneli = EkranDüzeni.SayfaOluştur("Rapor önizlemesi",
            "Veri kaynağını ve şablonu seçerek rapor akışını deneyin.");
        SayfaPaneli.Controls.Add(seçimPaneli);
        SayfaPaneli.Controls.Add(EkranDüzeni.BaşlıkOluştur("Sütun eşleştirme"));
        SayfaPaneli.Controls.Add(eşleştirmeTablosu);
        SayfaPaneli.Controls.Add(düğmePaneli);
        SayfaPaneli.Controls.Add(mesajEtiketi);
        SayfaPaneli.Controls.Add(önizlemeTablosu);
        SayfaPaneli.Controls.Add(dışaAktarmaPaneli);

        KaynakKutusu.SelectedIndexChanged += KaynakVeyaŞablonDeğişti;
        şablonKutusu.SelectedIndexChanged += KaynakVeyaŞablonDeğişti;
        KaynaklarıYükle(null);
    }

    public void KaynaklarıYükle(ÖrnekKaynak[]? güncelKaynaklar)
    {
        if (güncelKaynaklar != null && güncelKaynaklar.Length > 0)
        {
            aktifKaynaklar = güncelKaynaklar;
        }
        else
        {
            aktifKaynaklar = RaporÖnizleme.Kaynaklar;
        }

        seçimGüncelleniyor = true;
        KaynakKutusu.Items.Clear();
        foreach (ÖrnekKaynak kaynak in aktifKaynaklar)
        {
            KaynakKutusu.Items.Add(kaynak.Ad);
        }

        KaynakKutusu.SelectedIndex = 0;
        şablonKutusu.SelectedIndex = 0;
        seçimGüncelleniyor = false;
        EşleştirmeyiGüncelle();
    }

    public void SeçimleriSıfırla()
    {
        seçimGüncelleniyor = true;
        KaynakKutusu.SelectedIndex = 0;
        şablonKutusu.SelectedIndex = 0;
        seçimGüncelleniyor = false;
        EşleştirmeyiGüncelle();
    }

    private void KaynakVeyaŞablonDeğişti(object? gönderen, EventArgs olay)
    {
        if (!seçimGüncelleniyor && SayfaPaneli.Visible)
        {
            EşleştirmeyiGüncelle();
        }
    }

    private void EşleştirmeyiGüncelle()
    {
        ÖnizlemeyiTemizle();
        while (eşleştirmeTablosu.Controls.Count > 0)
        {
            Control kontrol = eşleştirmeTablosu.Controls[0];
            eşleştirmeTablosu.Controls.Remove(kontrol);
            kontrol.Dispose();
        }

        eşleştirmeKutuları.Clear();
        if (KaynakKutusu.SelectedIndex < 0 || şablonKutusu.SelectedIndex < 0)
        {
            return;
        }

        ÖrnekKaynak kaynak = aktifKaynaklar[KaynakKutusu.SelectedIndex];
        ÖrnekŞablon şablon = RaporÖnizleme.Şablonlar[şablonKutusu.SelectedIndex];
        eşleştirmeTablosu.RowCount = şablon.Sütunlar.Length;

        for (int satır = 0; satır < şablon.Sütunlar.Length; satır++)
        {
            string hedefSütun = şablon.Sütunlar[satır];
            ComboBox seçimKutusu = SeçimKutusuOluştur(hedefSütun);
            foreach (string kaynakSütun in kaynak.Sütunlar)
            {
                seçimKutusu.Items.Add(kaynakSütun);
            }

            seçimKutusu.SelectedIndex = şablon.VarsayılanEşleştirme[satır];
            seçimKutusu.SelectedIndexChanged += EşleştirmeDeğişti;
            eşleştirmeKutuları.Add(seçimKutusu);
            eşleştirmeTablosu.Controls.Add(EkranDüzeni.EtiketOluştur(hedefSütun), 0, satır);
            eşleştirmeTablosu.Controls.Add(seçimKutusu, 1, satır);
        }
    }

    private void EşleştirmeDeğişti(object? gönderen, EventArgs olay)
    {
        ÖnizlemeyiTemizle();
    }

    private void ÖnizlemeDüğmesineTıklandı(object? gönderen, EventArgs olay)
    {
        ÖnizlemeyiTemizle();
        int[] eşleştirme = new int[eşleştirmeKutuları.Count];
        for (int sıra = 0; sıra < eşleştirmeKutuları.Count; sıra++)
        {
            eşleştirme[sıra] = eşleştirmeKutuları[sıra].SelectedIndex;
            if (eşleştirme[sıra] == -1)
            {
                mesajEtiketi.Text = "Önizleme için her şablon alanına bir kaynak sütunu seçin.";
                return;
            }
        }

        ÖrnekKaynak kaynak = aktifKaynaklar[KaynakKutusu.SelectedIndex];
        ÖrnekŞablon şablon = RaporÖnizleme.Şablonlar[şablonKutusu.SelectedIndex];
        önizlemeVerisi = RaporÖnizleme.TabloOluştur(kaynak, şablon, eşleştirme);
        önizlemeTablosu.DataSource = önizlemeVerisi;
        önizlemeTablosu.Visible = true;
        dışaAktarmaPaneli.Visible = true;
        mesajEtiketi.Text = "Önizleme · " + önizlemeVerisi.Rows.Count + " satır";
    }

    private async void PdfDüğmesiTıklandı(object? gönderen, EventArgs olay)
    {
        await DışaAktar("pdf", "PDF belgesi (*.pdf)|*.pdf");
    }

    private async void ExcelDüğmesiTıklandı(object? gönderen, EventArgs olay)
    {
        await DışaAktar("xlsx", "Excel çalışma kitabı (*.xlsx)|*.xlsx");
    }

    private async void WordDüğmesiTıklandı(object? gönderen, EventArgs olay)
    {
        await DışaAktar("docx", "Word belgesi (*.docx)|*.docx");
    }

    private async Task DışaAktar(string uzantı, string dosyaTürü)
    {
        if (önizlemeVerisi == null || !dışaAktarmaPaneli.Enabled)
        {
            return;
        }

        DataTable aktifÖnizleme = önizlemeVerisi;
        string başlık = RaporÖnizleme.Şablonlar[şablonKutusu.SelectedIndex].Ad;
        string kaynak = aktifKaynaklar[KaynakKutusu.SelectedIndex].Ad;
        using SaveFileDialog dosya = new SaveFileDialog();
        dosya.Title = "Raporu kaydet";
        dosya.Filter = dosyaTürü;
        dosya.DefaultExt = uzantı;
        dosya.FileName = başlık + "." + uzantı;
        if (dosya.ShowDialog(SayfaPaneli.FindForm()) != DialogResult.OK)
        {
            return;
        }

        string dosyaYolu = dosya.FileName;
        using DataTable kopya = aktifÖnizleme.Copy();
        dışaAktarmaPaneli.Enabled = false;
        mesajEtiketi.Text = "Rapor hazırlanıyor…";
        string mesaj;
        try
        {
            await Task.Run(() => RaporDosyası.Kaydet(kopya, başlık, kaynak, dosyaYolu));
            mesaj = "Rapor kaydedildi · " + Path.GetFileName(dosyaYolu);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException
            or ArgumentException or InvalidOperationException)
        {
            mesaj = "Rapor kaydedilemedi. Dosya adını ve yazma iznini kontrol edin.";
        }

        if (!SayfaPaneli.IsDisposed)
        {
            dışaAktarmaPaneli.Enabled = true;
            if (önizlemeVerisi == aktifÖnizleme)
            {
                mesajEtiketi.Text = mesaj;
            }
        }
    }

    private void ÖnizlemeyiTemizle()
    {
        dışaAktarmaPaneli.Visible = false;
        önizlemeTablosu.Visible = false;
        önizlemeTablosu.DataSource = null;
        mesajEtiketi.Text = "";
        ÖnizlemeVerisiniSerbestBırak();
    }

    private void ÖnizlemeTablosuKapatıldı(object? gönderen, EventArgs olay)
    {
        ÖnizlemeVerisiniSerbestBırak();
    }

    private void ÖnizlemeVerisiniSerbestBırak()
    {
        if (önizlemeVerisi != null)
        {
            önizlemeVerisi.Dispose();
            önizlemeVerisi = null;
        }
    }

    private void ÖnizlemeHücresiniBiçimlendir(object? gönderen, DataGridViewCellFormattingEventArgs olay)
    {
        if (olay.Value is DateTime tarih)
        {
            olay.Value = tarih.ToString("dd.MM.yyyy");
            olay.FormattingApplied = true;
        }
        else if (olay.Value is decimal tutar)
        {
            olay.Value = tutar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
            olay.FormattingApplied = true;
        }
    }

    private static ComboBox SeçimKutusuOluştur(string ad)
    {
        ComboBox seçimKutusu = new ComboBox();
        seçimKutusu.AccessibleName = ad;
        seçimKutusu.DropDownStyle = ComboBoxStyle.DropDownList;
        seçimKutusu.Width = 230;
        return seçimKutusu;
    }

    private static FlowLayoutPanel SeçimAlanıOluştur(string başlık, ComboBox seçimKutusu)
    {
        FlowLayoutPanel alan = new FlowLayoutPanel();
        alan.FlowDirection = FlowDirection.TopDown;
        alan.WrapContents = false;
        alan.AutoSize = true;
        alan.Margin = new Padding(0, 0, 22, 0);
        alan.Controls.Add(EkranDüzeni.EtiketOluştur(başlık));
        alan.Controls.Add(seçimKutusu);
        return alan;
    }
}
