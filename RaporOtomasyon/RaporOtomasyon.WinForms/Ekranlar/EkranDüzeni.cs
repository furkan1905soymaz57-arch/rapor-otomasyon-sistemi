namespace RaporOtomasyon.Ekranlar;

internal static class EkranDüzeni
{
    public static readonly Color ArkaPlanRengi = Color.FromArgb(245, 247, 250);
    public static readonly Color MetinRengi = Color.FromArgb(24, 34, 48);
    public static readonly Color SolukMetinRengi = Color.FromArgb(95, 108, 125);
    public static readonly Color VurguRengi = Color.FromArgb(13, 71, 145);
    public static readonly Color AktifMenüRengi = Color.FromArgb(232, 240, 252);
    public static readonly Color KenarlıkRengi = Color.FromArgb(190, 198, 210);
    public static readonly Color ÇizgiRengi = Color.FromArgb(224, 229, 236);
    public static readonly Color HataRengi = Color.FromArgb(170, 35, 45);
    public static readonly Color BaşarıRengi = Color.FromArgb(20, 110, 65);

    public static FlowLayoutPanel SayfaOluştur(string başlık, string açıklama)
    {
        return SayfaOluştur(başlık, EtiketOluştur(açıklama));
    }

    public static FlowLayoutPanel SayfaOluştur(string başlık, Label açıklamaEtiketi)
    {
        FlowLayoutPanel sayfa = new FlowLayoutPanel();
        sayfa.Dock = DockStyle.Fill;
        sayfa.AutoScroll = true;
        sayfa.FlowDirection = FlowDirection.TopDown;
        sayfa.WrapContents = false;
        sayfa.Padding = new Padding(32, 24, 28, 20);
        sayfa.BackColor = ArkaPlanRengi;
        sayfa.Visible = false;

        Label başlıkEtiketi = EtiketOluştur(başlık);
        başlıkEtiketi.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        başlıkEtiketi.Margin = new Padding(0, 0, 0, 4);
        sayfa.Controls.Add(başlıkEtiketi);

        açıklamaEtiketi.ForeColor = SolukMetinRengi;
        açıklamaEtiketi.Margin = new Padding(0, 0, 0, 18);
        sayfa.Controls.Add(açıklamaEtiketi);
        return sayfa;
    }

    public static Panel OrtalanmışKutuSayfasıOluştur(Panel içKutu)
    {
        TableLayoutPanel sayfa = new TableLayoutPanel();
        sayfa.Dock = DockStyle.Fill;
        sayfa.AutoScroll = true;
        sayfa.BackColor = ArkaPlanRengi;
        sayfa.ColumnCount = 3;
        sayfa.RowCount = 3;
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        sayfa.Visible = false;

        içKutu.Anchor = AnchorStyles.None;
        sayfa.Controls.Add(içKutu, 1, 1);
        return sayfa;
    }

    public static FlowLayoutPanel FormKutusuOluştur()
    {
        FlowLayoutPanel kutu = new FlowLayoutPanel();
        kutu.FlowDirection = FlowDirection.TopDown;
        kutu.WrapContents = false;
        kutu.AutoSize = true;
        kutu.BackColor = Color.White;
        kutu.BorderStyle = BorderStyle.FixedSingle;
        kutu.Padding = new Padding(28, 24, 28, 22);
        return kutu;
    }

    public static PictureBox LogoOluştur(int genişlik, int yükseklik)
    {
        PictureBox logo = new PictureBox();
        logo.Size = new Size(genişlik, yükseklik);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.BackColor = Color.Transparent;

        string logoYolu = Path.Combine(AppContext.BaseDirectory, "logo.png");
        if (File.Exists(logoYolu))
        {
            logo.Image = Image.FromFile(logoYolu);
        }

        return logo;
    }

    public static Panel AyırıcıÇizgiOluştur(int genişlik)
    {
        Panel çizgi = new Panel();
        çizgi.Size = new Size(genişlik, 1);
        çizgi.BackColor = ÇizgiRengi;
        çizgi.Margin = new Padding(0, 10, 0, 12);
        return çizgi;
    }

    public static FlowLayoutPanel DüğmeSatırıOluştur(params Button[] düğmeler)
    {
        FlowLayoutPanel satır = new FlowLayoutPanel();
        satır.AutoSize = true;
        satır.WrapContents = false;
        satır.FlowDirection = FlowDirection.LeftToRight;
        satır.Margin = new Padding(0, 10, 0, 4);

        foreach (Button düğme in düğmeler)
        {
            satır.Controls.Add(düğme);
        }

        return satır;
    }

    public static Button MenüDüğmesiOluştur(string metin, EventHandler tıklama)
    {
        Button düğme = new Button();
        düğme.Text = metin;
        düğme.Size = new Size(190, 38);
        düğme.Margin = new Padding(0, 0, 0, 6);
        düğme.Padding = new Padding(12, 0, 10, 0);
        düğme.TextAlign = ContentAlignment.MiddleLeft;
        düğme.FlatStyle = FlatStyle.Flat;
        düğme.FlatAppearance.BorderSize = 0;
        düğme.BackColor = Color.White;
        düğme.ForeColor = MetinRengi;
        düğme.UseVisualStyleBackColor = false;
        düğme.Click += tıklama;
        return düğme;
    }

    public static Label EtiketOluştur(string metin)
    {
        Label etiket = new Label();
        etiket.Text = metin;
        etiket.AutoSize = true;
        etiket.MaximumSize = new Size(635, 0);
        etiket.Margin = new Padding(0, 6, 0, 4);
        return etiket;
    }

    public static Label BaşlıkOluştur(string metin)
    {
        Label etiket = EtiketOluştur(metin);
        etiket.Font = new Font("Segoe UI Semibold", 13);
        return etiket;
    }

    public static TextBox MetinKutusuOluştur(string ad, int karakterSınırı, bool şifre = false)
    {
        TextBox kutu = new TextBox();
        kutu.AccessibleName = ad;
        kutu.Width = 330;
        kutu.MaxLength = karakterSınırı;
        kutu.UseSystemPasswordChar = şifre;
        return kutu;
    }

    public static Button DüğmeOluştur(string metin, EventHandler tıklama, bool birincil = false)
    {
        Button düğme = new Button();
        düğme.Text = metin;
        düğme.AutoSize = true;
        düğme.MinimumSize = new Size(115, 36);
        düğme.Margin = new Padding(0, 4, 10, 4);
        düğme.Padding = new Padding(12, 0, 12, 0);
        düğme.FlatStyle = FlatStyle.Flat;
        düğme.BackColor = Color.White;
        düğme.ForeColor = MetinRengi;
        düğme.UseVisualStyleBackColor = false;
        düğme.FlatAppearance.BorderColor = KenarlıkRengi;
        if (birincil)
        {
            düğme.BackColor = VurguRengi;
            düğme.ForeColor = Color.White;
            düğme.FlatAppearance.BorderColor = VurguRengi;
        }

        düğme.Click += tıklama;
        return düğme;
    }
}
