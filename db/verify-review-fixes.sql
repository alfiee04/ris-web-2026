-- Безопасные SELECT для проверки исправлений Issues 9.1, 9.3 и 11.1.
-- 1. Тип и длина поля, ожидается character varying и 256.
SELECT column_name, data_type, character_maximum_length
FROM information_schema.columns
WHERE table_schema='public' AND table_name='users' AND column_name='password_hash';

-- 2. Справочники (3 роли и 4 статуса).
SELECT code, name FROM roles ORDER BY code;
SELECT code, name FROM booking_statuses ORDER BY code;

-- 3. Два внешних ключа (должны быть обе строки).
SELECT conname, pg_get_constraintdef(oid) AS definition
FROM pg_constraint
WHERE conname IN ('fk_users_roles_role','fk_bookings_booking_statuses_status')
ORDER BY conname;

-- 4. Хеши не раскрываются: только длина и признак формата Identity V3.
SELECT id, login, length(password_hash) AS hash_length,
       password_hash LIKE 'AQAAAA%' AS identity_v3_format
FROM users ORDER BY id;

-- 5. Существующие брони и их справочное наименование.
SELECT b.id, b.number, b.title, b.status, s.name AS status_name, b.assignee_user_id
FROM bookings b JOIN booking_statuses s ON s.code=b.status
ORDER BY b.id DESC;
