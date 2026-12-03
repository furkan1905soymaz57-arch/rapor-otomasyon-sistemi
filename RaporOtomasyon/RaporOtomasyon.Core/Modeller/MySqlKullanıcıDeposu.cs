using System.Security.Cryptography;
using MySqlConnector;

namespace RaporOtomasyon.Modeller;

public class MySqlKullanıcıDeposu
{
    private readonly string bağlantıMetni;

    public MySqlKullanıcıDeposu(string bağlantıMetni)
    {
        this.bağlantıMetni = bağlantıMetni;
    }

    public async Task<Kullanıcı?> KullanıcıyıDoğrula(string kullanıcıAdı, string şifre, CancellationToken iptalBelirteci)
    {
        string sorgu = "SELECT id, username, role, password_hash, password_salt, password_iterations "
            + "FROM users WHERE username = @username AND is_active = 1";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@username", MySqlDbType.VarChar, Kullanıcı.KullanıcıAdıSınırı).Value = kullanıcıAdı;

        using MySqlDataReader okuyucu = await komut.ExecuteReaderAsync(iptalBelirteci);
        if (!await okuyucu.ReadAsync(iptalBelirteci))
        {
            return null;
        }

        // Girilen şifrenin özetini hesapla ve kayıtlı özetle karşılaştır.
        byte[] kayıtlıŞifreÖzeti = okuyucu.GetFieldValue<byte[]>(3);
        byte[] şifreTuzu = okuyucu.GetFieldValue<byte[]>(4);
        int tekrarSayısı = okuyucu.GetInt32(5);
        byte[] girilenŞifreÖzeti = ŞifreÖzetiHesapla(şifre, şifreTuzu, tekrarSayısı, kayıtlıŞifreÖzeti.Length);

        if (!CryptographicOperations.FixedTimeEquals(girilenŞifreÖzeti, kayıtlıŞifreÖzeti))
        {
            return null;
        }

        KullanıcıRolü rol = KullanıcıRolü.Kullanıcı;
        if (okuyucu.GetString(2) == "admin")
        {
            rol = KullanıcıRolü.Yönetici;
        }

        return new Kullanıcı(okuyucu.GetInt32(0), okuyucu.GetString(1), rol);
    }

    public async Task KullanıcıEkle(string kullanıcıAdı, string ePosta, string şifre, CancellationToken iptalBelirteci)
    {
        string sorgu = "INSERT INTO users (username, email, password_hash, password_salt, password_iterations) "
            + "VALUES (@username, @email, @hash, @salt, @iterations)";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        const int tekrarSayısı = 600000;
        byte[] şifreTuzu = RandomNumberGenerator.GetBytes(16);
        byte[] şifreÖzeti = ŞifreÖzetiHesapla(şifre, şifreTuzu, tekrarSayısı, 32);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@username", MySqlDbType.VarChar, Kullanıcı.KullanıcıAdıSınırı).Value = kullanıcıAdı;
        komut.Parameters.Add("@email", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;
        komut.Parameters.Add("@hash", MySqlDbType.Binary, şifreÖzeti.Length).Value = şifreÖzeti;
        komut.Parameters.Add("@salt", MySqlDbType.Binary, şifreTuzu.Length).Value = şifreTuzu;
        komut.Parameters.Add("@iterations", MySqlDbType.Int32).Value = tekrarSayısı;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task KullanıcıEkleYönetici(string kullanıcıAdı, string ePosta, string şifre, KullanıcıRolü rol, bool aktifMi, CancellationToken iptalBelirteci)
    {
        string sorgu = "INSERT INTO users (username, email, password_hash, password_salt, password_iterations, role, is_active) "
            + "VALUES (@username, @email, @hash, @salt, @iterations, @role, @active)";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        const int tekrarSayısı = 600000;
        byte[] şifreTuzu = RandomNumberGenerator.GetBytes(16);
        byte[] şifreÖzeti = ŞifreÖzetiHesapla(şifre, şifreTuzu, tekrarSayısı, 32);
        string rolMetni = rol == KullanıcıRolü.Yönetici ? "admin" : "user";

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@username", MySqlDbType.VarChar, Kullanıcı.KullanıcıAdıSınırı).Value = kullanıcıAdı;
        komut.Parameters.Add("@email", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;
        komut.Parameters.Add("@hash", MySqlDbType.Binary, şifreÖzeti.Length).Value = şifreÖzeti;
        komut.Parameters.Add("@salt", MySqlDbType.Binary, şifreTuzu.Length).Value = şifreTuzu;
        komut.Parameters.Add("@iterations", MySqlDbType.Int32).Value = tekrarSayısı;
        komut.Parameters.Add("@role", MySqlDbType.VarChar, 10).Value = rolMetni;
        komut.Parameters.Add("@active", MySqlDbType.Bool).Value = aktifMi;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task KullanıcıGüncelle(int kimlik, string kullanıcıAdı, string ePosta, string? yeniŞifre, KullanıcıRolü rol, bool aktifMi, CancellationToken iptalBelirteci)
    {
        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        string rolMetni = rol == KullanıcıRolü.Yönetici ? "admin" : "user";
        using MySqlCommand komut = new MySqlCommand();
        komut.Connection = bağlantı;

        if (string.IsNullOrEmpty(yeniŞifre))
        {
            komut.CommandText = "UPDATE users SET username = @username, email = @email, role = @role, is_active = @active WHERE id = @id";
        }
        else
        {
            const int tekrarSayısı = 600000;
            byte[] şifreTuzu = RandomNumberGenerator.GetBytes(16);
            byte[] şifreÖzeti = ŞifreÖzetiHesapla(yeniŞifre, şifreTuzu, tekrarSayısı, 32);

            komut.CommandText = "UPDATE users SET username = @username, email = @email, password_hash = @hash, "
                + "password_salt = @salt, password_iterations = @iterations, role = @role, is_active = @active WHERE id = @id";
            komut.Parameters.Add("@hash", MySqlDbType.Binary, şifreÖzeti.Length).Value = şifreÖzeti;
            komut.Parameters.Add("@salt", MySqlDbType.Binary, şifreTuzu.Length).Value = şifreTuzu;
            komut.Parameters.Add("@iterations", MySqlDbType.Int32).Value = tekrarSayısı;
        }

        komut.Parameters.Add("@username", MySqlDbType.VarChar, Kullanıcı.KullanıcıAdıSınırı).Value = kullanıcıAdı;
        komut.Parameters.Add("@email", MySqlDbType.VarChar, Kullanıcı.EPostaSınırı).Value = ePosta;
        komut.Parameters.Add("@role", MySqlDbType.VarChar, 10).Value = rolMetni;
        komut.Parameters.Add("@active", MySqlDbType.Bool).Value = aktifMi;
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = kimlik;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task KullanıcıSil(int kimlik, CancellationToken iptalBelirteci)
    {
        string sorgu = "DELETE FROM users WHERE id = @id";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        komut.Parameters.Add("@id", MySqlDbType.Int32).Value = kimlik;
        await komut.ExecuteNonQueryAsync(iptalBelirteci);
    }

    public async Task<List<KullanıcıÖzeti>> KullanıcılarıListele(CancellationToken iptalBelirteci)
    {
        string sorgu = "SELECT id, username, email, role, is_active, created_at FROM users ORDER BY id ASC";

        using MySqlConnection bağlantı = new MySqlConnection(bağlantıMetni);
        await bağlantı.OpenAsync(iptalBelirteci);

        using MySqlCommand komut = new MySqlCommand(sorgu, bağlantı);
        using MySqlDataReader okuyucu = await komut.ExecuteReaderAsync(iptalBelirteci);

        List<KullanıcıÖzeti> liste = new List<KullanıcıÖzeti>();
        while (await okuyucu.ReadAsync(iptalBelirteci))
        {
            KullanıcıRolü rol = KullanıcıRolü.Kullanıcı;
            if (okuyucu.GetString(3) == "admin")
            {
                rol = KullanıcıRolü.Yönetici;
            }

            KullanıcıÖzeti özet = new KullanıcıÖzeti(
                okuyucu.GetInt32(0),
                okuyucu.GetString(1),
                okuyucu.GetString(2),
                rol,
                okuyucu.GetBoolean(4),
                okuyucu.GetDateTime(5));

            liste.Add(özet);
        }

        return liste;
    }

    internal static byte[] ŞifreÖzetiHesapla(string şifre, byte[] şifreTuzu, int tekrarSayısı, int özetUzunluğu)
    {
        return Rfc2898DeriveBytes.Pbkdf2(şifre, şifreTuzu, tekrarSayısı, HashAlgorithmName.SHA256, özetUzunluğu);
    }
}
