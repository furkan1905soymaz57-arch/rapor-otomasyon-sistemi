USE rapor_otomasyon;

CREATE TABLE IF NOT EXISTS kullanici_tablolari (
    id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(60) NOT NULL UNIQUE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS tablo_kayitlari (
    id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    tablo_id INT UNSIGNED NOT NULL,
    islem_tarihi DATE NOT NULL,
    firma VARCHAR(120) NOT NULL,
    urun VARCHAR(120) NOT NULL,
    adet INT NOT NULL,
    toplam_tutar DECIMAL(12, 2) NOT NULL,
    FOREIGN KEY (tablo_id) REFERENCES kullanici_tablolari(id) ON DELETE CASCADE
);

INSERT IGNORE INTO kullanici_tablolari (ad) VALUES
    ('Satış kayıtları'),
    ('Alım kayıtları');

INSERT INTO tablo_kayitlari (tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar)
SELECT t.id, '2026-11-16', 'Mavi Ofis', 'A4 kâğıt', 24, 2880.00
FROM kullanici_tablolari t
WHERE t.ad = 'Satış kayıtları'
  AND NOT EXISTS (SELECT 1 FROM tablo_kayitlari k WHERE k.tablo_id = t.id AND k.firma = 'Mavi Ofis' AND k.urun = 'A4 kâğıt');

INSERT INTO tablo_kayitlari (tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar)
SELECT t.id, '2026-11-17', 'Kent Kırtasiye', 'Kartuş', 8, 4960.00
FROM kullanici_tablolari t
WHERE t.ad = 'Satış kayıtları'
  AND NOT EXISTS (SELECT 1 FROM tablo_kayitlari k WHERE k.tablo_id = t.id AND k.firma = 'Kent Kırtasiye' AND k.urun = 'Kartuş');

INSERT INTO tablo_kayitlari (tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar)
SELECT t.id, '2026-11-18', 'Nova Lojistik', 'Dosya klasörü', 36, 3240.00
FROM kullanici_tablolari t
WHERE t.ad = 'Satış kayıtları'
  AND NOT EXISTS (SELECT 1 FROM tablo_kayitlari k WHERE k.tablo_id = t.id AND k.firma = 'Nova Lojistik' AND k.urun = 'Dosya klasörü');

INSERT INTO tablo_kayitlari (tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar)
SELECT t.id, '2026-11-16', 'Ada Tedarik', 'A4 kâğıt', 48, 3840.00
FROM kullanici_tablolari t
WHERE t.ad = 'Alım kayıtları'
  AND NOT EXISTS (SELECT 1 FROM tablo_kayitlari k WHERE k.tablo_id = t.id AND k.firma = 'Ada Tedarik' AND k.urun = 'A4 kâğıt');

INSERT INTO tablo_kayitlari (tablo_id, islem_tarihi, firma, urun, adet, toplam_tutar)
SELECT t.id, '2026-11-18', 'Eksen Ticaret', 'Dosya klasörü', 60, 3600.00
FROM kullanici_tablolari t
WHERE t.ad = 'Alım kayıtları'
  AND NOT EXISTS (SELECT 1 FROM tablo_kayitlari k WHERE k.tablo_id = t.id AND k.firma = 'Eksen Ticaret' AND k.urun = 'Dosya klasörü');

GRANT INSERT (username, email, password_hash, password_salt, password_iterations, role, is_active),
      UPDATE (username, email, password_hash, password_salt, password_iterations, role, is_active),
      DELETE
ON rapor_otomasyon.users TO 'rapor_app'@'127.0.0.1';

GRANT SELECT, INSERT, UPDATE, DELETE ON rapor_otomasyon.kullanici_tablolari TO 'rapor_app'@'127.0.0.1';
GRANT SELECT, INSERT, UPDATE, DELETE ON rapor_otomasyon.tablo_kayitlari TO 'rapor_app'@'127.0.0.1';
FLUSH PRIVILEGES;
