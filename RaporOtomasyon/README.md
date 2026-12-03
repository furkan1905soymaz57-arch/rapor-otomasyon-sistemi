# Rapor Otomasyon Sistemi

Satış, satın alma ve finans ekipleri için C# WinForms masaüstü uygulaması. Örnek alım ve satış verilerini hazır bir rapor şablonunun sütunlarına eşleştirir ve sonucu tabloda gösterir. Üçüncü aşamada kullanıcılar kendi hesaplarını oluşturabilir. Önizlenen raporlar PDF, Excel ve Word olarak kaydedilebilir. Kayıtlı e-posta ile şifre sıfırlama yapılabilir.

## EXE ile açma

Windows x64 için hazırlanan `bin/CalistirXampp/RaporOtomasyon-XAMPP.exe` dosyasını çift tıklayarak açın. .NET 10 Masaüstü Çalışma Zamanı ve `C:\xampp` altında XAMPP gerekir. Uygulama, XAMPP’nin MariaDB sunucusunu gerektiğinde başlatmayı dener ve bağlantı portunu XAMPP’nin `my.ini` dosyasındaki `[mysqld]` bölümünden okur. Bu bilgisayarda port `8080`.

Açılışta XAMPP’deki `rapor_app` hesabının parolasını girin. Parola uygulama oturumu süresince bellekte kullanılır. Sonraki ekranda uygulama kullanıcı adınız ve şifrenizle giriş yapın.

## Hazır kurulumda çalıştırma

XAMPP ve veritabanı hazırsa [RaporOtomasyon.slnx](RaporOtomasyon.slnx) dosyasını Visual Studio'da açın. Çözüm Gezgini'nde `RaporOtomasyon.WinForms` projesine sağ tıklayıp **Başlangıç Projesi Olarak Ayarla** seçeneğini seçin ve **F5**'e basın.

| Uygulama hesabı | Demo şifresi | Erişim |
| --- | --- | --- |
| `demo` | `12345` | Ana ekran ve rapor önizlemesi |
| `admin` | `12345` | Ana ekran, rapor önizlemesi ve yönetim alanı |

`12345` şifresini yalnızca yerel gösterim hesaplarında kullanın.

Önceki haftalarda kurulan MySQL hesabına kayıt ekleme yetkisi vermek için [Yönetim ve şifre sıfırlama kurulumu](#yönetim-ve-şifre-sıfırlama-kurulumu) adımını uygulayın.

## Başka bir Windows bilgisayarda kurulum

Windows, .NET 10 SDK ve XAMPP gerekir. Visual Studio kullanacaksanız **.NET masaüstü geliştirme** iş yükü de kurulu olmalıdır.

### 1. Veritabanını hazırlayın

XAMPP Kontrol Panelinden **MySQL**’i başlatın. XAMPP’nin `[mysqld]` portunu kullanarak `127.0.0.1` adresine veritabanı yönetici hesabıyla bağlanın. Aşağıdaki dosyaları sırayla çalıştırın.

1. [01-schema.sql](database/01-schema.sql) `rapor_otomasyon` veritabanını ve `users` tablosunu oluşturur.
2. [02-demo-users.sql](database/02-demo-users.sql) yerel gösterim hesaplarını ekler. Önceki sürümden kalan demo hesaplarında eski varsayılan şifreyi `12345` ile değiştirir.

Aynı MySQL oturumunda uygulamanın kullanacağı `rapor_app` hesabını oluşturun. `MYSQL_HESAP_PAROLASI` yerine bu MySQL hesabı için ayrı bir parola belirleyin.

```sql
CREATE USER 'rapor_app'@'127.0.0.1' IDENTIFIED BY 'MYSQL_HESAP_PAROLASI';
GRANT SELECT ON rapor_otomasyon.users TO 'rapor_app'@'127.0.0.1';
```

#### Yönetim ve şifre sıfırlama kurulumu

XAMPP veritabanında aşağıdaki dosyaları yönetici hesabıyla sırayla çalıştırın.

1. [03-kayit-yetkisi.sql](database/03-kayit-yetkisi.sql)
2. [04-yonetim-ve-tablolar.sql](database/04-yonetim-ve-tablolar.sql)
3. [05-sifre-sifirlama.sql](database/05-sifre-sifirlama.sql)

`05-sifre-sifirlama.sql` dosyası `sifre_sifirlama_kodlari` tablosunu oluşturur ve `rapor_app` hesabına bu tablo için gerekli yetkileri verir. `users` tablosundaki şifre alanlarını güncelleme yetkisini 04 numaralı dosya verir.

### 2. Uygulamayı açın

EXE’yi veya Visual Studio projesini açıp `rapor_app` için belirlediğiniz parolayı girin. PowerShell'den çalıştırmak için çözüm klasöründe şu komutu kullanın.

```powershell
dotnet run --project .\RaporOtomasyon.WinForms
```

Uygulama giriş ekranında `demo` ve `12345` ile oturum açın. Bağlantı hatasında XAMPP MySQL’in çalıştığını, SQL dosyalarının XAMPP sunucusunda uygulandığını ve `rapor_app` parolasının doğru olduğunu kontrol edin.

## Kullanıcı kaydını deneme

1. Giriş ekranında **Kayıt ol** düğmesine basın ve kullanılmamış bir kullanıcı adı, e-posta adresi ve şifre girin.
2. **Kayıt ol** düğmesine basın. Başarılı kayıttan sonra giriş ekranı açılır ve kullanıcı adı otomatik doldurulur. Aynı şifreyle giriş yapın.
3. Boş alan, hatalı e-posta veya daha önce kullanılmış bir kullanıcı adı ya da e-posta ile kayıt yapmayı deneyerek uyarıları kontrol edin.

Yeni hesap `users` tablosuna normal kullanıcı rolüyle eklenir. Şifre için kullanıcıya özel tuz ve PBKDF2-SHA256 özeti saklanır. Kullanıcı adı ve e-posta adresinin benzersizliği MySQL tablosunda denetlenir.

## Rapor önizlemesini deneme

Ana ekrandan **Rapor önizlemesi hazırla** seçeneğini açın. **Satış kayıtları** veri kaynağını ve **İşlem özeti** şablonunu seçin. Örnek sütun eşleştirmelerini inceleyin, isterseniz değiştirin ve **Önizle**'ye basın. Tabloda üç satır görünür.

Önizleme açıldığında **PDF indir**, **Excel indir** veya **Word indir** ile dosya konumunu seçin. Dosya, önizlemedeki sütun sırasını ve satırları kullanır. Excel’de tarih ve sayı hücreleri hesaplamaya uygun biçimde kaydedilir.

## Şifremi unuttum

Giriş ekranındaki **Şifremi unuttum** bağlantısından kayıtlı e-posta adresinize 6 haneli doğrulama kodu isteyin. E-postanıza gelen 6 haneli kodu ve yeni şifrenizi girerek şifrenizi güncelleyin. Kod 10 dakika geçerlidir ve şifre güncellendikten sonra veritabanından silinir.

E-posta gönderimi C# içinde yerleşik `System.Net.Mail.SmtpClient` ile yapılır. Güvenlik nedeniyle e-posta şifresi kodun içine yazılmaz; uygulamayı açtığınız PowerShell oturumunda kendi SMTP sağlayıcınızın ayarlarını ortam değişkeni olarak girin (örneğin Gmail için `smtp.gmail.com` ve port `587`). Parola PowerShell 7’de gizli girişle alınır ve yalnızca o oturumda tutulur.

```powershell
$env:RAPOR_SMTP_HOST = 'smtp.gmail.com'
$env:RAPOR_SMTP_PORT = '587'
$env:RAPOR_SMTP_FROM = 'ornek@gmail.com'
$env:RAPOR_SMTP_USERNAME = 'ornek@gmail.com'
$env:RAPOR_SMTP_PASSWORD = Read-Host 'SMTP uygulama parolası' -MaskInput
& '.\bin\CalistirXampp\RaporOtomasyon-XAMPP.exe'
```

`System.Net.Mail.SmtpClient` için 587 portu (STARTTLS) kullanılmalıdır. Kimlik doğrulama istemeyen yerel SMTP test sunucularında (`localhost` / `127.0.0.1`) kullanıcı adı ve parola ayarları boş bırakılabilir.

## Ekranlar ve mimari

- Giriş → ana ekran → veri kaynağı ve şablon seçimi → sütun eşleştirme → önizleme → ana ekran.
- Yönetim alanına yönetici erişebilir. Şablon yönetimi bu ekranda sonraki hafta için planlanmıştır. Oturumu kapatma giriş ekranına döndürür.
- **Modeller** kullanıcı verilerini, parametreli MySQL giriş ve kayıt sorgularını ve örnek rapor verilerini içerir.
- **Ekranlar** WinForms ekranlarını, seçimleri, sonuç tablosunu ve uyarıları gösterir.
- **Denetleyiciler** kayıt işlemini `KayıtDenetleyicisi` ile yürütür. `OturumDenetleyicisi` giriş doğrulamasını, aktif oturumu ve yönetici erişimini yönetir.

`users` tablosu aktif hesapları ve rollerini tutar. Sonraki aşamalar için `report_templates` tablosu şablon adını, alanlarını ve oluşturan kullanıcıyı tutacak. `report_runs` tablosu şablonu, kaynak adını, çalıştıran kullanıcıyı, zamanı ve durumu kaydedecek. Kullanıcıdan şablonlara ve rapor çalıştırmalarına, şablondan rapor çalıştırmalarına bire çok ilişki planlanmıştır.

## Benzer uygulamalar

- **Excel Power Query** birden çok kaynaktan veri alır ve yüklemeden önce tekrar kullanılabilir dönüşümler uygular. [Microsoft](https://learn.microsoft.com/en-us/power-query/power-query-what-is-power-query)
- **Power BI Report Builder** baskıya ve paylaşıma uygun, sayfa düzeni belirlenmiş raporlar hazırlar. [Microsoft](https://learn.microsoft.com/en-us/power-bi/paginated-reports/paginated-reports-report-builder-power-bi)
- **JasperReports Library** Java uygulamalarında veriyi rapor şablonlarına yerleştirip farklı biçimlere aktarır. [Jaspersoft](https://community.jaspersoft.com/files/file/153-jasperreports-library/)

Bu proje, alım ve satış ekipleri için Türkçe bir Windows arayüzünde sektörlerine uygun örnek kaynaklar, hazır işletme şablonları ve sütun eşleştirmesini tek bir önizleme akışında birleştirir.
