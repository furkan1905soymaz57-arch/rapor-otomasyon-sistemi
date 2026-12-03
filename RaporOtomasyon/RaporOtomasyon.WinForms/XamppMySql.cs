using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using MySqlConnector;

namespace RaporOtomasyon;

internal static class XamppMySql
{
    private const string XamppKlasörü = @"C:\xampp";
    private static readonly string AyarDosyası = Path.Combine(XamppKlasörü, "mysql", "bin", "my.ini");

    public static int PortuOku()
    {
        if (!File.Exists(AyarDosyası))
        {
            return 8080;
        }

        bool sunucuAyarları = false;
        foreach (string satır in File.ReadLines(AyarDosyası))
        {
            string ayar = satır.Trim();
            if (ayar.StartsWith('['))
            {
                sunucuAyarları = string.Equals(ayar, "[mysqld]", StringComparison.OrdinalIgnoreCase);
            }

            if (sunucuAyarları && ayar.StartsWith("port", StringComparison.OrdinalIgnoreCase))
            {
                string[] parçalar = ayar.Split('=', 2);
                if (parçalar.Length == 2 && string.Equals(parçalar[0].Trim(), "port", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(parçalar[1].Trim(), out int port) && port > 0 && port <= 65535)
                {
                    return port;
                }
            }
        }

        return 8080;
    }

    public static string BağlantıMetniOluştur(int port, string şifre)
    {
        MySqlConnectionStringBuilder ayar = new MySqlConnectionStringBuilder();
        ayar.Server = "127.0.0.1";
        ayar.Port = (uint)port;
        ayar.Database = "rapor_otomasyon";
        ayar.UserID = "rapor_app";
        ayar.Password = şifre;
        ayar.ConnectionTimeout = 5;
        return ayar.ConnectionString;
    }

    public static bool Başlat(int port)
    {
        if (PortAçıkMı(port))
        {
            return true;
        }

        string sunucu = Path.Combine(XamppKlasörü, "mysql", "bin", "mysqld.exe");
        if (!File.Exists(sunucu) || !File.Exists(AyarDosyası))
        {
            return false;
        }

        ProcessStartInfo başlatma = new ProcessStartInfo();
        başlatma.FileName = sunucu;
        başlatma.WorkingDirectory = XamppKlasörü;
        başlatma.UseShellExecute = false;
        başlatma.CreateNoWindow = true;
        başlatma.ArgumentList.Add("--defaults-file=" + AyarDosyası);
        başlatma.ArgumentList.Add("--standalone");

        try
        {
            using Process? işlem = Process.Start(başlatma);
            for (int sıra = 0; sıra < 30; sıra++)
            {
                if (PortAçıkMı(port))
                {
                    return true;
                }

                if (işlem == null || işlem.HasExited)
                {
                    return false;
                }

                Thread.Sleep(250);
            }
        }
        catch (Win32Exception)
        {
            return false;
        }

        return false;
    }

    private static bool PortAçıkMı(int port)
    {
        using TcpClient istemci = new TcpClient();
        using CancellationTokenSource süre = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
        try
        {
            istemci.ConnectAsync(IPAddress.Loopback, port, süre.Token).GetAwaiter().GetResult();
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
}
