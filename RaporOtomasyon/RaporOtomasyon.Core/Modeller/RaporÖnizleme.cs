using System.Data;
using MySqlConnector;

namespace RaporOtomasyon.Modeller;

public class ÖrnekKaynak
{
    public string Ad { get; }
    public string[] Sütunlar { get; }
    public object[][] Satırlar { get; }

    public ÖrnekKaynak(string ad, string[] sütunlar, object[][] satırlar)
    {
        Ad = ad;
        Sütunlar = sütunlar;
        Satırlar = satırlar;
    }
}

public class ÖrnekŞablon
{
    public string Ad { get; }
    public string[] Sütunlar { get; }
    public int[] VarsayılanEşleştirme { get; }

    public ÖrnekŞablon(string ad, string[] sütunlar, int[] varsayılanEşleştirme)
    {
        Ad = ad;
        Sütunlar = sütunlar;
        VarsayılanEşleştirme = varsayılanEşleştirme;
    }
}

public class TabloBilgisi
{
    public const int AdSınırı = 60;

    public int Kimlik { get; }
    public string Ad { get; }

    public TabloBilgisi(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
    }

    public override string ToString()
    {
        return Ad;
    }
}

public class TabloSatırı
{
    public const int FirmaSınırı = 120;
    public const int ÜrünSınırı = 120;

    public int Kimlik { get; }
    public int TabloKimliği { get; }
    public DateTime İşlemTarihi { get; }
    public string Firma { get; }
    public string Ürün { get; }
    public int Adet { get; }
    public decimal ToplamTutar { get; }

    public TabloSatırı(int kimlik, int tabloKimliği, DateTime işlemTarihi, string firma, string ürün, int adet, decimal toplamTutar)
    {
        Kimlik = kimlik;
        TabloKimliği = tabloKimliği;
        İşlemTarihi = işlemTarihi;
        Firma = firma;
        Ürün = ürün;
        Adet = adet;
        ToplamTutar = toplamTutar;
    }
}

public class MySqlTabloDeposu
{
    private readonly string bağlantıMetni;

    public MySqlTabloDeposu(string bağlantıMetni)
    {
        this.bağlantıMetni = bağlantıMetni;
    }

    public async Task<List<TabloBilgisi>> TablolarıListele(CancellationToken iptalBelirteci)
    {
        string sorgu = "SELECT id, ad FROM kullanici_tablolari ORDER BY id ASC";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        using MySqlDataReader okuyucu = await komut.ExecuteReaderAsync(iptalBelirteci);

        List<TabloBilgisi> tablolar = new List<TabloBilgisi>();
        while (await okuyucu.ReadAsync(iptalBelirteci))
        {
            tablolar.Add(new TabloBilgisi(okuyucu.GetInt32(0), okuyucu.GetString(1)));
        }

        return tablolar;
    }

    public async Task TabloEkle(string ad, CancellationToken iptalBelirteci)
    {
        string sorgu = "INSERT INTO kullanici_tablolari (ad) VALUES (@ad)";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@ad", MySqlDbType.VarChar, TabloBilgisi.AdSınırı).Value = ad;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task TabloGüncelle(int kimlik, string yeniAd, CancellationToken iptalBelirteci)
    {
        string sorgu = "UPDATE kullanici_tablolari SET ad = @ad WHERE id = @id";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@ad", MySqlDbType.VarChar, TabloBilgisi.AdSınırı).Value = yeniAd;
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = kimlik;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task TabloSil(int kimlik, CancellationToken iptalBelirteci)
    {
        string sorgu = "DELETE FROM kullanici_tablolari WHERE id = @id";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = kimlik;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task<List<TabloSatırı>> SatırlarıListele(int tabloKimliği, CancellationToken iptalBelirteci)
    {
        string sorgu = "SELECT id, tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar "
            + "FROM tablo_kayitlari WHERE tablo_id = @tabloId ORDER BY id ASC";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@tabloId", MySqlDbType.Int32).Value = tabloKimliği;

        using MySqlDataReader okuyucu = await komut.ExecuteReaderAsync(iptalBelirteci);
        List<TabloSatırı> satırlar = new List<TabloSatırı>();
        while (await okuyucu.ReadAsync(iptalBelirteci))
        {
            satırlar.Add(new TabloSatırı(
                okuyucu.GetInt32(0),
                okuyucu.GetInt32(1),
                okuyucu.GetDateTime(2),
                okuyucu.GetString(3),
                okuyucu.GetString(4),
                okuyucu.GetInt32(5),
                okuyucu.GetDecimal(6)));
        }

        return satırlar;
    }

    public async Task SatırEkle(int tabloKimliği, DateTime tarih, string firma, string ürün, int adet, decimal toplamTutar, CancellationToken iptalBelirteci)
    {
        string sorgu = "INSERT INTO tablo_kayitlari (tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar) "
            + "VALUES (@tabloId, @tarih, @firma, @urun, @adet, @tutar)";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@tabloId", MySqlDbType.Int32).Value = tabloKimliği;
        komut.Parameters.Add("@tarih", MySqlDbType.Date).Value = tarih.Date;
        komut.Parameters.Add("@firma", MySqlDbType.VarChar, TabloSatırı.FirmaSınırı).Value = firma;
        komut.Parameters.Add("@urun", MySqlDbType.VarChar, TabloSatırı.ÜrünSınırı).Value = ürün;
        komut.Parameters.Add("@adet", MySqlDbType.Int32).Value = adet;
        komut.Parameters.Add("@tutar", MySqlDbType.Decimal).Value = toplamTutar;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task SatırGüncelle(int satırKimliği, DateTime tarih, string firma, string ürün, int adet, decimal toplamTutar, CancellationToken iptalBelirteci)
    {
        string sorgu = "UPDATE tablo_kayitlari SET islem_tarihi = @tarih, firma = @firma, urun = @urun, "
            + "adet = @adet, toplam_tutar = @tutar WHERE id = @id";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@tarih", MySqlDbType.Date).Value = tarih.Date;
        komut.Parameters.Add("@firma", MySqlDbType.VarChar, TabloSatırı.FirmaSınırı).Value = firma;
        komut.Parameters.Add("@urun", MySqlDbType.VarChar, TabloSatırı.ÜrünSınırı).Value = ürün;
        komut.Parameters.Add("@adet", MySqlDbType.Int32).Value = adet;
        komut.Parameters.Add("@tutar", MySqlDbType.Decimal).Value = toplamTutar;
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = satırKimliği;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task SatırSil(int satırKimliği, CancellationToken iptalBelirteci)
    {
        string sorgu = "DELETE FROM tablo_kayitlari WHERE id = @id";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = satırKimliği;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }
}

public static class RaporÖnizleme
{
    public static ÖrnekKaynak[] Kaynaklar { get; } =
    {
        new ÖrnekKaynak(
            "Satış kayıtları",
            new string[] { "İşlem tarihi", "Müşteri", "Ürün", "Adet", "Toplam (TL)" },
            new object[][]
            {
                new object[] { new DateTime(2026, 11, 16), "Mavi Ofis", "A4 kâğıt", 24, 2880m },
                new object[] { new DateTime(2026, 11, 17), "Kent Kırtasiye", "Kartuş", 8, 4960m },
                new object[] { new DateTime(2026, 11, 18), "Nova Lojistik", "Dosya klasörü", 36, 3240m }
            }),
        new ÖrnekKaynak(
            "Alım kayıtları",
            new string[] { "İşlem tarihi", "Tedarikçi", "Ürün", "Adet", "Toplam (TL)" },
            new object[][]
            {
                new object[] { new DateTime(2026, 11, 16), "Ada Tedarik", "A4 kâğıt", 48, 3840m },
                new object[] { new DateTime(2026, 11, 18), "Eksen Ticaret", "Dosya klasörü", 60, 3600m }
            })
    };

    public static ÖrnekŞablon[] Şablonlar { get; } =
    {
        // Sayılar, kaynak tablodaki sütunların sıfırdan başlayan sırasıdır.
        new ÖrnekŞablon("İşlem özeti", new string[] { "Tarih", "Firma", "Tutar (TL)" }, new int[] { 0, 1, 4 }),
        new ÖrnekŞablon("Ürün hareketi", new string[] { "Tarih", "Ürün", "Miktar", "Tutar (TL)" }, new int[] { 0, 2, 3, 4 })
    };

    public static DataTable TabloOluştur(ÖrnekKaynak kaynak, ÖrnekŞablon şablon, int[] eşleştirme)
    {
        string hataMesajı = "Her şablon alanı için bir kaynak sütunu seçin.";
        if (eşleştirme.Length != şablon.Sütunlar.Length)
        {
            throw new ArgumentException(hataMesajı);
        }

        foreach (int kaynakSütunSırası in eşleştirme)
        {
            if (kaynakSütunSırası < 0 || kaynakSütunSırası >= kaynak.Sütunlar.Length)
            {
                throw new ArgumentException(hataMesajı);
            }
        }

        DataTable sonuç = new DataTable();
        foreach (string sütun in şablon.Sütunlar)
        {
            sonuç.Columns.Add(sütun, typeof(object));
        }

        foreach (object[] kaynakSatırı in kaynak.Satırlar)
        {
            DataRow raporSatırı = sonuç.NewRow();
            for (int sütunSırası = 0; sütunSırası < eşleştirme.Length; sütunSırası++)
            {
                int kaynakSütunSırası = eşleştirme[sütunSırası];
                raporSatırı[sütunSırası] = kaynakSatırı[kaynakSütunSırası];
            }

            sonuç.Rows.Add(raporSatırı);
        }

        return sonuç;
    }
}
