-- rapor_app hesabı oluşturulduktan sonra MySQL yöneticisi olarak çalıştırın.
GRANT INSERT (username, email, password_hash, password_salt, password_iterations)
ON rapor_otomasyon.users TO 'rapor_app'@'127.0.0.1';
