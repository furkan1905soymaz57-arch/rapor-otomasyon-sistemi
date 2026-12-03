using System.Net.Mail;
using MySqlConnector;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Denetleyiciler;

public class OturumDenetleyicisi
{
    private readonly MySqlKullanıcıDeposu? kullanıcıDeposu;

    public Kullanıcı? AktifKullanıcı { get; private set; }

    public OturumDenetleyicisi(MySqlKullanıcıDeposu? kullanıcıDeposu)
    {
        this.kullanıcıDeposu = kullanıcıDeposu;
    }

    public bool YöneticiMi()
    {
        return AktifKullanıcı != null && AktifKullanıcı.Rol == KullanıcıRolü.Yönetici;
    }

    public async Task<string?> GirişYap(string kullanıcıAdı, string şifre, CancellationToken iptalBelirteci)
    {
        kullanıcıAdı = kullanıcıAdı.Trim();
        if (kullanıcıAdı.Length == 0 || kullanıcıAdı.Length > Kullanıcı.KullanıcıAdıSınırı
            || şifre.Length == 0 || şifre.Length > Kullanıcı.ŞifreSınırı)
        {
            return "Kullanıcı adınızı ve şifrenizi kontrol edin.";
        }

        if (kullanıcıDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış. Kurulum adımları README dosyasında.";
        }

        try
        {
            Kullanıcı? kullanıcı = await kullanıcıDeposu.KullanıcıyıDoğrula(kullanıcıAdı, şifre, iptalBelirteci);
            if (kullanıcı == null)
            {
                return "Kullanıcı adı veya şifre hatalı.";
            }

            AktifKullanıcı = kullanıcı;
            return null;
        }
        catch (MySqlException)
        {
            return "MySQL bağlantısı veya sorgusu başarısız. Sunucuyu, bağlantı ayarlarını ve tablo kurulumunu kontrol edin.";
        }
        catch (ArgumentException)
        {
            return "MySQL bağlantı ayarı geçersiz. Bağlantı metnini kontrol edin.";
        }
    }

    public async Task<List<KullanıcıÖzeti>?> KullanıcılarıGetir(CancellationToken iptalBelirteci)
    {
        if (!YöneticiMi() || kullanıcıDeposu == null)
        {
            return null;
        }

        try
        {
            return await kullanıcıDeposu.KullanıcılarıListele(iptalBelirteci);
        }
        catch (MySqlException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    public async Task<string?> YöneticiKullanıcıEkle(string kullanıcıAdı, string ePosta, string şifre, KullanıcıRolü rol, bool aktifMi, CancellationToken iptalBelirteci)
    {
        if (!YöneticiMi())
        {
            return "Bu işlem için yönetici yetkisi gerekir.";
        }

        kullanıcıAdı = kullanıcıAdı.Trim();
        ePosta = ePosta.Trim();

        if (kullanıcıAdı.Length == 0 || ePosta.Length == 0 || string.IsNullOrWhiteSpace(şifre))
        {
            return "Kullanıcı adı, e-posta ve şifre alanlarını doldurun.";
        }

        if (kullanıcıAdı.Length > Kullanıcı.KullanıcıAdıSınırı || şifre.Length > Kullanıcı.ŞifreSınırı)
        {
            return "Kullanıcı adı veya şifre izin verilen uzunluğu aşıyor.";
        }

        if (ePosta.Length > Kullanıcı.EPostaSınırı || !MailAddress.TryCreate(ePosta, out MailAddress? adres)
            || adres.Address != ePosta)
        {
            return "Geçerli bir e-posta adresi girin.";
        }

        if (kullanıcıDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await kullanıcıDeposu.KullanıcıEkleYönetici(kullanıcıAdı, ePosta, şifre, rol, aktifMi, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<string?> YöneticiKullanıcıGüncelle(int kimlik, string kullanıcıAdı, string ePosta, string yeniŞifre, KullanıcıRolü rol, bool aktifMi, CancellationToken iptalBelirteci)
    {
        if (!YöneticiMi() || AktifKullanıcı == null)
        {
            return "Bu işlem için yönetici yetkisi gerekir.";
        }

        kullanıcıAdı = kullanıcıAdı.Trim();
        ePosta = ePosta.Trim();

        if (kullanıcıAdı.Length == 0 || ePosta.Length == 0)
        {
            return "Kullanıcı adı ve e-posta alanları boş olamaz.";
        }

        if (kullanıcıAdı.Length > Kullanıcı.KullanıcıAdıSınırı || yeniŞifre.Length > Kullanıcı.ŞifreSınırı)
        {
            return "Kullanıcı adı veya şifre izin verilen uzunluğu aşıyor.";
        }

        if (ePosta.Length > Kullanıcı.EPostaSınırı || !MailAddress.TryCreate(ePosta, out MailAddress? adres)
            || adres.Address != ePosta)
        {
            return "Geçerli bir e-posta adresi girin.";
        }

        if (kimlik == AktifKullanıcı.Kimlik && (rol != KullanıcıRolü.Yönetici || !aktifMi))
        {
            return "Kendi aktif yönetici hesabınızın yetkisini veya durumunu kapatamazsınız.";
        }

        if (kullanıcıDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            string? şifreDeğeri = string.IsNullOrWhiteSpace(yeniŞifre) ? null : yeniŞifre;
            await kullanıcıDeposu.KullanıcıGüncelle(kimlik, kullanıcıAdı, ePosta, şifreDeğeri, rol, aktifMi, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    public async Task<string?> YöneticiKullanıcıSil(int kimlik, CancellationToken iptalBelirteci)
    {
        if (!YöneticiMi() || AktifKullanıcı == null)
        {
            return "Bu işlem için yönetici yetkisi gerekir.";
        }

        if (kimlik == AktifKullanıcı.Kimlik)
        {
            return "Kendi aktif yönetici hesabınızı silemezsiniz.";
        }

        if (kullanıcıDeposu == null)
        {
            return "MySQL bağlantısı ayarlanmamış.";
        }

        try
        {
            await kullanıcıDeposu.KullanıcıSil(kimlik, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return MySqlHataMesajı(hata);
        }
    }

    private static string MySqlHataMesajı(MySqlException hata)
    {
        if (hata.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            return "Bu kullanıcı adı veya e-posta adresi zaten kullanılıyor.";
        }

        if (hata.ErrorCode == MySqlErrorCode.TableAccessDenied || hata.ErrorCode == MySqlErrorCode.ColumnAccessDenied)
        {
            return "Veritabanı yetkisi eksik. database/04-yonetim-ve-tablolar.sql dosyasını MySQL'de çalıştırın.";
        }

        return "MySQL işlemi başarısız oldu.";
    }

    public void OturumuKapat()
    {
        AktifKullanıcı = null;
    }
}
