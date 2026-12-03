using System.Net.Mail;
using MySqlConnector;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Denetleyiciler;

public class KayıtDenetleyicisi
{
    private readonly MySqlKullanıcıDeposu? kullanıcıDeposu;

    public KayıtDenetleyicisi(MySqlKullanıcıDeposu? kullanıcıDeposu)
    {
        this.kullanıcıDeposu = kullanıcıDeposu;
    }

    public async Task<string?> KayıtOl(string kullanıcıAdı, string ePosta, string şifre, CancellationToken iptalBelirteci)
    {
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
            return "MySQL bağlantısı ayarlanmamış. Kurulum adımları README dosyasında.";
        }

        try
        {
            await kullanıcıDeposu.KullanıcıEkle(kullanıcıAdı, ePosta, şifre, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            if (hata.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return "Bu kullanıcı adı veya e-posta adresi zaten kullanılıyor.";
            }

            if (hata.ErrorCode == MySqlErrorCode.TableAccessDenied || hata.ErrorCode == MySqlErrorCode.ColumnAccessDenied)
            {
                return "Kayıt veritabanına yazılamadı. README dosyasındaki MySQL kayıt yetkisi adımını kontrol edin.";
            }

            return "Kayıt sırasında MySQL bağlantısı veya sorgusu başarısız oldu.";
        }
        catch (ArgumentException)
        {
            return "MySQL bağlantı ayarı geçersiz. Bağlantı metnini kontrol edin.";
        }
    }
}
