USE rapor_otomasyon;

DROP TABLE IF EXISTS sifre_sifirlama_kodlari;

CREATE TABLE sifre_sifirlama_kodlari (
    id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    kullanici_id INT UNSIGNED NOT NULL UNIQUE,
    eposta VARCHAR(254) NOT NULL,
    kod VARCHAR(6) NOT NULL,
    son_kullanim DATETIME NOT NULL,
    FOREIGN KEY (kullanici_id) REFERENCES users(id) ON DELETE CASCADE
);

GRANT SELECT, INSERT, UPDATE, DELETE ON rapor_otomasyon.sifre_sifirlama_kodlari
TO 'rapor_app'@'127.0.0.1';
FLUSH PRIVILEGES;
