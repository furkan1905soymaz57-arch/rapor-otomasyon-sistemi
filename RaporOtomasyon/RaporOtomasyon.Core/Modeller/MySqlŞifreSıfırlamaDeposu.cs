using System.Security.Cryptography;
using MySqlConnector;

namespace RaporOtomasyon.Modeller;

public class ŞifreSıfırlamaKodu
{
    public int KullanıcıKimliği { get; }
    public string EPosta { get; }
    public string Kod { get; }
    public DateTime SonKullanım { get; }

    public ŞifreSıfırlamaKodu(int kullanıcıKimliği, string ePosta, string kod, DateTime sonKullanım)
    {
        KullanıcıKimliği = kullanıcıKimliği;
        EPosta = ePosta;
        Kod = kod;
        SonKullanım = sonKullanım;
    }
}

public class MySqlŞifreSıfırlamaDeposu
{
    private readonly string bağlantıMetni;

    public MySqlŞifreSıfırlamaDeposu(string bağlantıMetni)
    {
        this.bağlantıMetni = bağlantıMetni;
    }

    public async Task<int?> AktifKullanıcıKimliğiniBul(string ePosta, CancellationToken iptalBelirteci)
    {
        string sorgu = "SELECT id FROM users WHERE email = @eposta AND is_active = 1";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@eposta", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;

        using MySqlDataReader okuyucu = await komut.ExecuteReaderAsync(iptalBelirteci);
        if (!await okuyucu.ReadAsync(iptalBelirteci))
        {
            return null;
        }

        return okuyucu.GetInt32(0);
    }

    public async Task KodKaydet(int kullanıcıKimliği, string ePosta, string kod, DateTime sonKullanım, CancellationToken iptalBelirteci)
    {
        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        // Kullanıcının daha önce istediği eski kod varsa sil.
        string silSorgusu = "DELETE FROM sifre_sifirlama_kodlari WHERE kullanici_id = @kullaniciId";
        using MySqlCommand silKomutu = new MySqlCommand(silSorgusu, bağlantı);
        silKomutu.Parameters.Add("@kullaniciId", MySqlDbType.Int32).Value = kullanıcıKimliği;
        await silKomutu.ExecuteNonQueryAsync(iptalBelirteci);

        // Yeni 6 haneli kodu ve son kullanım tarihini kaydet.
        string ekleSorgusu = "INSERT INTO sifre_sifirlama_kodlari (kullanici_id, eposta, kod, son_kullanim) "
            + "VALUES (@kullaniciId, @eposta, @kod, @sonKullanim)";
        using MySqlCommand ekleKomutu = new MySqlCommand(ekleSorgusu, bağlantı);
        ekleKomutu.Parameters.Add("@kullaniciId", MySqlDbType.Int32).Value = kullanıcıKimliği;
        ekleKomutu.Parameters.Add("@eposta", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;
        ekleKomutu.Parameters.Add("@kod", MySqlDbType.VarChar, 6).Value = kod;
        ekleKomutu.Parameters.Add("@sonKullanim", MySqlDbType.DateTime).Value = sonKullanım;
        await ekleKomutu.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task<ŞifreSıfırlamaKodu?> KoduGetir(string ePosta, CancellationToken iptalBelirteci)
    {
        string sorgu = "SELECT kullanici_id, eposta, kod, son_kullanim "
            + "FROM sifre_sifirlama_kodlari WHERE eposta = @eposta";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@eposta", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;

        using MySqlDataReader okuyucu = await komut.ExecuteReaderAsync(iptalBelirteci);
        if (!await okuyucu.ReadAsync(iptalBelirteci))
        {
            return null;
        }

        return new ŞifreSıfırlamaKodu(
            okuyucu.GetInt32(0),
            okuyucu.GetString(1),
            okuyucu.GetString(2),
            okuyucu.GetDateTime(3));
    }

    public async Task<bool> ŞifreyiGüncelle(int kullanıcıKimliği, string ePosta, string yeniŞifre, CancellationToken iptalBelirteci)
    {
        const int tekrarSayısı = 600000;
        byte[] şifreTuzu = RandomNumberGenerator.GetBytes(16);
        byte[] şifreÖzeti = MySqlKullanıcıDeposu.ŞifreÖzetiHesapla(yeniŞifre, şifreTuzu, tekrarSayısı, 32);

        string sorgu = "UPDATE users SET password_hash = @hash, password_salt = @salt, "
            + "password_iterations = @iterations WHERE id = @id AND email = @eposta AND is_active = 1";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@hash", MySqlDbType.Binary, şifreÖzeti.Length).Value = şifreÖzeti;
        komut.Parameters.Add("@salt", MySqlDbType.Binary, şifreTuzu.Length).Value = şifreTuzu;
        komut.Parameters.Add("@iterations", MySqlDbType.Int32).Value = tekrarSayısı;
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = kullanıcıKimliği;
        komut.Parameters.Add("@eposta", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;

        int etkilenenSatır = await komut.ExecuteNonQueryAsync(iptalBelirteci);
        return etkilenenSatır > 0;
    }

    public async Task KoduSil(int kullanıcıKimliği, CancellationToken iptalBelirteci)
    {
        string sorgu = "DELETE FROM sifre_sifirlama_kodlari WHERE kullanici_id = @kullaniciId";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@kullaniciId", MySqlDbType.Int32).Value = kullanıcıKimliği;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }
}
