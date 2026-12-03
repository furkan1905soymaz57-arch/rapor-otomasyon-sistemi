using System.Net;
using System.Net.Mail;
using System.Text;

namespace RaporOtomasyon.Modeller;

public class ŞifreSıfırlamaPostası
{
    private readonly string sunucu;
    private readonly int port;
    private readonly string gönderen;
    private readonly string kullanıcıAdı;
    private readonly string parola;
    private readonly bool portGeçerli;

    public ŞifreSıfırlamaPostası()
    {
        // SMTP şifresi güvenlik için kaynak koda yazılmaz, ortam değişkenlerinden okunur.
        sunucu = OrtamDeğişkeniOku("RAPOR_SMTP_HOST");
        kullanıcıAdı = OrtamDeğişkeniOku("RAPOR_SMTP_USERNAME");
        gönderen = OrtamDeğişkeniOku("RAPOR_SMTP_FROM");

        string? parolaDeğeri = Environment.GetEnvironmentVariable("RAPOR_SMTP_PASSWORD");
        if (string.IsNullOrWhiteSpace(parolaDeğeri))
        {
            parola = "";
        }
        else
        {
            parola = parolaDeğeri;
        }

        string portMetni = OrtamDeğişkeniOku("RAPOR_SMTP_PORT");
        if (portMetni.Length == 0)
        {
            port = 587;
            portGeçerli = true;
        }
        else
        {
            portGeçerli = int.TryParse(portMetni, out port) && port > 0 && port <= 65535;
        }

        // Gönderen adres boş bırakıldıysa kullanıcı adı gönderen olarak kullanılır.
        if (gönderen.Length == 0 && kullanıcıAdı.Length > 0)
        {
            gönderen = kullanıcıAdı;
        }

        // Sunucu yazılmadıysa ve kullanıcı bilgileri girildiyse Gmail SMTP kullanılır.
        if (sunucu.Length == 0 && kullanıcıAdı.Length > 0)
        {
            sunucu = "smtp.gmail.com";
        }
    }

    public bool AyarlarHazırMı()
    {
        if (sunucu.Length == 0 || !portGeçerli || gönderen.Length == 0)
        {
            return false;
        }

        if (!MailAddress.TryCreate(gönderen, out _))
        {
            return false;
        }

        bool yerelSunucu = YerelSunucuMu();
        if (yerelSunucu)
        {
            bool ikisiDeBoş = kullanıcıAdı.Length == 0 && parola.Length == 0;
            bool ikisiDeDolu = kullanıcıAdı.Length > 0 && parola.Length > 0;
            return ikisiDeBoş || ikisiDeDolu;
        }

        return kullanıcıAdı.Length > 0 && parola.Length > 0;
    }

    public async Task KoduGönder(string alıcıEPosta, string kod, CancellationToken iptalBelirteci)
    {
        if (port == 465)
        {
            throw new InvalidOperationException("SMTP portu olarak 465 yerine 587 (STARTTLS) kullanın.");
        }

        using MailMessage mesaj = new MailMessage();
        mesaj.From = new MailAddress(gönderen, "Rapor Otomasyon Sistemi");
        mesaj.To.Add(alıcıEPosta);
        mesaj.Subject = "Rapor Otomasyon - Şifre Sıfırlama Kodu";
        mesaj.SubjectEncoding = Encoding.UTF8;
        mesaj.BodyEncoding = Encoding.UTF8;
        mesaj.Body = "Merhaba,\n\n"
            + "Şifre sıfırlama doğrulama kodunuz: " + kod + "\n\n"
            + "Bu kod 10 dakika boyunca geçerlidir.\n"
            + "Kodu uygulamadaki Şifremi unuttum ekranına girerek yeni şifrenizi belirleyebilirsiniz.\n"
            + "Bu isteği siz yapmadıysanız bu e-postayı dikkate almayın.";

        using SmtpClient istemci = new SmtpClient(sunucu, port);
        istemci.DeliveryMethod = SmtpDeliveryMethod.Network;
        istemci.Timeout = 15000;
        istemci.EnableSsl = !YerelSunucuMu() || kullanıcıAdı.Length > 0;

        if (kullanıcıAdı.Length > 0)
        {
            istemci.UseDefaultCredentials = false;
            istemci.Credentials = new NetworkCredential(kullanıcıAdı, parola);
        }

        await istemci.SendMailAsync(mesaj, iptalBelirteci);
    }

    private bool YerelSunucuMu()
    {
        return string.Equals(sunucu, "localhost", StringComparison.OrdinalIgnoreCase)
            || sunucu == "127.0.0.1";
    }

    private static string OrtamDeğişkeniOku(string ad)
    {
        string? değer = Environment.GetEnvironmentVariable(ad);
        if (string.IsNullOrWhiteSpace(değer))
        {
            return "";
        }

        return değer.Trim();
    }
}
