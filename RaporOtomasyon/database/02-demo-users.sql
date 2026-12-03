-- Yalnızca yerel demo veritabanında çalıştırın.
USE rapor_otomasyon;

INSERT INTO users (username, email, password_hash, password_salt, password_iterations, role) VALUES
    ('demo', 'demo@example.test', UNHEX('029f048dc54c6e7a6270df04af299d7f0c9720cf6083c32bc7e18358955620ba'), UNHEX('4a17c888b17bfc47547b602bf6b96733'), 600000, 'user'),
    ('admin', 'admin@example.test', UNHEX('d98621dc40fb552fbab717a5be33c782e5a64d34fac53a732b0938385897f401'), UNHEX('f9815fb63ae6c9e2f29a556b6a0fcef1'), 600000, 'admin')
ON DUPLICATE KEY UPDATE id = users.id;

-- Önceki sürümün varsayılan demo şifrelerini güncelle.
UPDATE users
SET password_hash = UNHEX('029f048dc54c6e7a6270df04af299d7f0c9720cf6083c32bc7e18358955620ba')
WHERE username = 'demo' AND email = 'demo@example.test'
    AND password_salt = UNHEX('4a17c888b17bfc47547b602bf6b96733') AND password_iterations = 600000
    AND password_hash = UNHEX('b8784edc7106da357bf12a0636618f82581c5aca75eea7b76b260128527c2e3d');

UPDATE users
SET password_hash = UNHEX('d98621dc40fb552fbab717a5be33c782e5a64d34fac53a732b0938385897f401')
WHERE username = 'admin' AND email = 'admin@example.test'
    AND password_salt = UNHEX('f9815fb63ae6c9e2f29a556b6a0fcef1') AND password_iterations = 600000
    AND password_hash = UNHEX('eaa31fa71259bee443a1aecb59cb3deabc73b6ba0910b494ec9a8ce0f0119123');
