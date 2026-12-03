using MySqlConnector;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Denetleyiciler;

public class TabloDenetleyicisi
{
    private readonly MySqlTabloDeposu? tabloDeposu;

    public TabloDenetleyicisi(MySqlTabloDeposu? tabloDeposu)
    {
        this.tabloDeposu = tabloDeposu;
    }

    public async Task<List<TabloBilgisi>?> TablolarıGetir(CancellationToken iptalBelirteci)
    {
        if (tabloDeposu == null)
        {
            return null;
        }

        try
        {
            return await tabloDeposu.TablolarıListele(iptalBelirteci);
        }
        catch (MySqlException)
        {
            return null;
        }
    }

    public async Task<string?> TabloEkle(string ad, CancellationToken iptalBelirteci)
    {
        ad = ad.Trim();
        if (ad.Length == 0)
        {
            return "Tablo adını girin.";
        }

        if (ad.Length > TabloBilgisi.AdSınırı)
        {
            return "Tablo adı en fazla " + TabloBilgisi.AdSınırı + " karakter olabilir.";
        }

        if (tabloDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await tabloDeposu.TabloEkle(ad, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<string?> TabloGüncelle(int kimlik, string yeniAd, CancellationToken iptalBelirteci)
    {
        yeniAd = yeniAd.Trim();
        if (yeniAd.Length == 0)
        {
            return "Yeni tablo adını girin.";
        }

        if (yeniAd.Length > TabloBilgisi.AdSınırı)
        {
            return "Tablo adı en fazla " + TabloBilgisi.AdSınırı + " karakter olabilir.";
        }

        if (tabloDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await tabloDeposu.TabloGüncelle(kimlik, yeniAd, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<string?> TabloSil(int kimlik, CancellationToken iptalBelirteci)
    {
        if (tabloDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await tabloDeposu.TabloSil(kimlik, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<List<TabloSatırı>?> SatırlarıGetir(int tabloKimliği, CancellationToken iptalBelirteci)
    {
        if (tabloDeposu == null)
        {
            return null;
        }

        try
        {
            return await tabloDeposu.SatırlarıListele(tabloKimliği, iptalBelirteci);
        }
        catch (MySqlException)
        {
            return null;
        }
    }

    public async Task<string?> SatırEkle(int tabloKimliği, DateTime tarih, string firma, string ürün, int adet, decimal toplamTutar, CancellationToken iptalBelirteci)
    {
        string? doğrulama = SatırDoğrula(firma, ürün, adet, toplamTutar);
        if (doğrulama != null)
        {
            return doğrulama;
        }

        if (tabloDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await tabloDeposu.SatırEkle(tabloKimliği, tarih, firma.Trim(), ürün.Trim(), adet, toplamTutar, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<string?> SatırGüncelle(int satırKimliği, DateTime tarih, string firma, string ürün, int adet, decimal toplamTutar, CancellationToken iptalBelirteci)
    {
        string? doğrulama = SatırDoğrula(firma, ürün, adet, toplamTutar);
        if (doğrulama != null)
        {
            return doğrulama;
        }

        if (tabloDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await tabloDeposu.SatırGüncelle(satırKimliği, tarih, firma.Trim(), ürün.Trim(), adet, toplamTutar, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<string?> SatırSil(int satırKimliği, CancellationToken iptalBelirteci)
    {
        if (tabloDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await tabloDeposu.SatırSil(satırKimliği, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<ÖrnekKaynak[]?> RaporKaynaklarınıGetir(CancellationToken iptalBelirteci)
    {
        List<TabloBilgisi>? tablolar = await TablolarıGetir(iptalBelirteci);
        if (tablolar == null || tablolar.Count == 0)
        {
            return null;
        }

        string[] sütunlar = new string[] { "İşlem tarihi", "Firma", "Ürün", "Adet", "Toplam (TL)" };
        List<ÖrnekKaynak> kaynaklar = new List<ÖrnekKaynak>();

        foreach (TabloBilgisi tablo in tablolar)
        {
            List<TabloSatırı>? satırlar = await SatırlarıGetir(tablo.Kimlik, iptalBelirteci);
            if (satırlar == null)
            {
                return null;
            }

            object[][] veriSatırları = new object[satırlar.Count][];
            for (int i = 0; i < satırlar.Count; i++)
            {
                TabloSatırı satır = satırlar[i];
                veriSatırları[i] = new object[]
                {
                    satır.İşlemTarihi,
                    satır.Firma,
                    satır.Ürün,
                    satır.Adet,
                    satır.ToplamTutar
                };
            }

            kaynaklar.Add(new ÖrnekKaynak(tablo.Ad, sütunlar, veriSatırları));
        }

        return kaynaklar.ToArray();
    }

    private static string? SatırDoğrula(string firma, string ürün, int adet, decimal toplamTutar)
    {
        firma = firma.Trim();
        ürün = ürün.Trim();

        if (firma.Length == 0 || ürün.Length == 0)
        {
            return "Firma ve ürün alanlarını doldurun.";
        }

        if (firma.Length > TabloSatırı.FirmaSınırı || ürün.Length > TabloSatırı.ÜrünSınırı)
        {
            return "Firma veya ürün adı çok uzun.";
        }

        if (adet <= 0)
        {
            return "Adet sıfırdan büyük bir tam sayı olmalıdır.";
        }

        if (toplamTutar < 0)
        {
            return "Toplam tutar negatif olamaz.";
        }

        return null;
    }

    private static string MySqlHataMesajı(MySqlException hata)
    {
        if (hata.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            return "Bu isimde bir tablo zaten var.";
        }

        if (hata.ErrorCode == MySqlErrorCode.TableAccessDenied
            || hata.ErrorCode == MySqlErrorCode.ColumnAccessDenied
            || hata.ErrorCode == MySqlErrorCode.NoSuchTable)
        {
            return "Tablo kurulumu eksik. database/04-yonetim-ve-tablolar.sql dosyasını MySQL'de çalıştırın.";
        }

        return "MySQL işlemi başarısız oldu.";
    }
}
