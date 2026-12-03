using System.Net.Mail;
using MySqlConnector;
using RaporOtomasyon.Modeller;

namespace RaporOtomasyon.Denetleyiciler;

public class ŞifreSıfırlamaDenetleyicisi
{
    private readonly MySqlŞifreSıfırlamaDeposu depo;
    private readonly ŞifreSıfırlamaPostası posta;

    public ŞifreSıfırlamaDenetleyicisi(string bağlantıMetni)
    {
        depo = new MySqlŞifreSıfırlamaDeposu(bağlantıMetni);
        posta = new ŞifreSıfırlamaPostası();
    }

    public async Task<string?> KodGönder(string ePosta, CancellationToken iptalBelirteci)
    {
        ePosta = ePosta.Trim();
        if (ePosta.Length == 0)
        {
            return "E-posta adresini girin.";
        }

        if (!EPostaGeçerliMi(ePosta))
        {
            return "Geçerli bir e-posta adresi girin.";
        }

        if (!posta.AyarlarHazırMı())
        {
            return "E-posta (SMTP) ayarları yapılmamış. README dosyasındaki SMTP ayarlarını kontrol edin.";
        }

        int? kullanıcıKimliği = null;
        bool kodKaydedildi = false;

        try
        {
            kullanıcıKimliği = await depo.AktifKullanıcıKimliğiniBul(ePosta, iptalBelirteci);
            if (kullanıcıKimliği == null)
            {
                return "Bu e-posta adresine kayıtlı aktif bir kullanıcı bulunamadı.";
            }

            // 100000 ile 999999 arasında 6 haneli doğrulama kodu üret.
            string kod = Random.Shared.Next(100000, 1000000).ToString();
            DateTime sonKullanım = DateTime.Now.AddMinutes(10);

            await depo.KodKaydet(kullanıcıKimliği.Value, ePosta, kod, sonKullanım, iptalBelirteci);
            kodKaydedildi = true;

            await posta.KoduGönder(ePosta, kod, iptalBelirteci);
            return null;
        }
        catch (SmtpFailedRecipientException)
        {
            await BaşarısızKoduTemizle(kullanıcıKimliği, kodKaydedildi, iptalBelirteci);
            return "Alıcı e-posta adresine ulaşılamadı. E-posta adresini kontrol edin.";
        }
        catch (SmtpException hata)
        {
            await BaşarısızKoduTemizle(kullanıcıKimliği, kodKaydedildi, iptalBelirteci);
            return SmtpHataMesajı(hata);
        }
        catch (FormatException)
        {
            await BaşarısızKoduTemizle(kullanıcıKimliği, kodKaydedildi, iptalBelirteci);
            return "Gönderici veya alıcı e-posta adresi formatı geçersiz.";
        }
        catch (InvalidOperationException hata)
        {
            await BaşarısızKoduTemizle(kullanıcıKimliği, kodKaydedildi, iptalBelirteci);
            return hata.Message;
        }
        catch (MySqlException hata)
        {
            return VeritabanıHataMesajı(hata);
        }
        catch (ArgumentException)
        {
            return "MySQL veya e-posta bağlantı ayarlarını kontrol edin.";
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            await BaşarısızKoduTemizle(kullanıcıKimliği, kodKaydedildi, iptalBelirteci);
            return "E-posta gönderimi sırasında beklenmeyen bir hata oluştu.";
        }
    }

    public async Task<string?> ŞifreyiYenile(string ePosta, string kod, string yeniŞifre, CancellationToken iptalBelirteci)
    {
        ePosta = ePosta.Trim();
        kod = kod.Trim();

        if (ePosta.Length == 0)
        {
            return "E-posta adresini girin.";
        }

        if (!EPostaGeçerliMi(ePosta))
        {
            return "Geçerli bir e-posta adresi girin.";
        }

        if (!KodGeçerliMi(kod))
        {
            return "E-postanıza gelen 6 haneli sayısal kodu girin.";
        }

        if (string.IsNullOrWhiteSpace(yeniŞifre))
        {
            return "Yeni şifre alanını doldurun.";
        }

        if (yeniŞifre.Length > Kullanıcı.ŞifreSınırı)
        {
            return "Yeni şifre izin verilen uzunluğu aşıyor.";
        }

        try
        {
            ŞifreSıfırlamaKodu? kayıt = await depo.KoduGetir(ePosta, iptalBelirteci);
            if (kayıt == null)
            {
                return "Bu e-posta adresi için kayıtlı doğrulama kodu bulunamadı. Önce kod isteyin.";
            }

            if (DateTime.Now > kayıt.SonKullanım)
            {
                await depo.KoduSil(kayıt.KullanıcıKimliği, iptalBelirteci);
                return "Doğrulama kodunun süresi dolmuş. Yeni bir kod isteyin.";
            }

            if (kayıt.Kod != kod)
            {
                return "Doğrulama kodu hatalı. E-postanıza gelen 6 haneli kodu kontrol edin.";
            }

            bool güncellendi = await depo.ŞifreyiGüncelle(kayıt.KullanıcıKimliği, kayıt.EPosta, yeniŞifre, iptalBelirteci);
            if (!güncellendi)
            {
                return "Aktif kullanıcı hesabı bulunamadı.";
            }

            await depo.KoduSil(kayıt.KullanıcıKimliği, iptalBelirteci);
            return null;
        }
        catch (MySqlException hata)
        {
            return VeritabanıHataMesajı(hata);
        }
        catch (ArgumentException)
        {
            return "MySQL bağlantı ayarlarını kontrol edin.";
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            return "Şifre güncellenirken beklenmeyen bir hata oluştu.";
        }
    }

    private async Task BaşarısızKoduTemizle(int? kullanıcıKimliği, bool kodKaydedildi, CancellationToken iptalBelirteci)
    {
        if (!kodKaydedildi || kullanıcıKimliği == null)
        {
            return;
        }

        try
        {
            await depo.KoduSil(kullanıcıKimliği.Value, iptalBelirteci);
        }
        catch (Exception)
        {
            // E-posta hatasından sonra temizleme başarısız olursa asıl hata mesajını bozma.
        }
    }

    private static bool EPostaGeçerliMi(string ePosta)
    {
        if (ePosta.Length == 0 || ePosta.Length > Kullanıcı.EPostaSınırı)
        {
            return false;
        }

        if (!MailAddress.TryCreate(ePosta, out MailAddress? adres))
        {
            return false;
        }

        if (adres.Address != ePosta || !adres.Host.Contains('.'))
        {
            return false;
        }

        if (adres.Host.StartsWith('.') || adres.Host.EndsWith('.'))
        {
            return false;
        }

        return true;
    }

    private static bool KodGeçerliMi(string kod)
    {
        if (kod.Length != 6)
        {
            return false;
        }

        foreach (char karakter in kod)
        {
            if (!char.IsDigit(karakter))
            {
                return false;
            }
        }

        return true;
    }

    private static string SmtpHataMesajı(SmtpException hata)
    {
        if (hata.StatusCode == SmtpStatusCode.MustIssueStartTlsFirst
            || hata.Message.Contains("535")
            || hata.Message.Contains("5.7.8"))
        {
            return "SMTP giriş bilgileri hatalı. E-posta adresini ve uygulama şifresini kontrol edin.";
        }

        if (hata.StatusCode == SmtpStatusCode.MailboxUnavailable)
        {
            return "Alıcı e-posta adresi bulunamadı veya posta kutusuna ulaşılamadı.";
        }

        return "E-posta gönderilemedi. SMTP sunucusunu, portu ve internet bağlantınızı kontrol edin.";
    }

    private static string VeritabanıHataMesajı(MySqlException hata)
    {
        if (hata.ErrorCode == MySqlErrorCode.NoSuchTable)
        {
            return "Şifre sıfırlama tablosu eksik. database/05-sifre-sifirlama.sql dosyasını MySQL'de çalıştırın.";
        }

        if (hata.ErrorCode == MySqlErrorCode.TableAccessDenied || hata.ErrorCode == MySqlErrorCode.ColumnAccessDenied)
        {
            return "Veritabanı yetkisi eksik. database/05-sifre-sifirlama.sql dosyasını yönetici olarak çalıştırın.";
        }

        return "MySQL bağlantısı veya sorgusu başarısız oldu. XAMPP MySQL sunucusunu kontrol edin.";
    }
}
