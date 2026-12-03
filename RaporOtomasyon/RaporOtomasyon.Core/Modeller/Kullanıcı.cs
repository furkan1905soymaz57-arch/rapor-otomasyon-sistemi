namespace RaporOtomasyon.Modeller;

public enum KullanıcıRolü
{
    Kullanıcı,
    Yönetici
}

public class Kullanıcı
{
    public const int KullanıcıAdıSınırı = 50;
    public const int EPostaSınırı = 254;
    public const int ŞifreSınırı = 256;

    public int Kimlik { get; }
    public string KullanıcıAdı { get; }
    public KullanıcıRolü Rol { get; }

    public Kullanıcı(int kimlik, string kullanıcıAdı, KullanıcıRolü rol)
    {
        Kimlik = kimlik;
        KullanıcıAdı = kullanıcıAdı;
        Rol = rol;
    }
}

public class KullanıcıÖzeti
{
    public int Kimlik { get; }
    public string KullanıcıAdı { get; }
    public string EPosta { get; }
    public KullanıcıRolü Rol { get; }
    public bool AktifMi { get; }
    public DateTime KayıtTarihi { get; }

    public KullanıcıÖzeti(int kimlik, string kullanıcıAdı, string ePosta, KullanıcıRolü rol, bool aktifMi, DateTime kayıtTarihi)
    {
        Kimlik = kimlik;
        KullanıcıAdı = kullanıcıAdı;
        EPosta = ePosta;
        Rol = rol;
        AktifMi = aktifMi;
        KayıtTarihi = kayıtTarihi;
    }
}
