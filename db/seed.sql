-- ЛР9. В отдельной базе antrakt_sql; сначала выполнить schema.sql.
-- Хеши ASP.NET Identity PasswordHasher созданы для случайных одноразовых паролей,
-- исходные пароли не сохранены. Для входа API активирует seed-хеши из Demo:Password
-- при первом запуске Development. Официальный путь приложения: EF migrations + dotnet run.
-- SQL-скрипты — отдельная лабораторная проверка структуры. Не накатывать поверх EF.
BEGIN;
INSERT INTO roles(code,name) VALUES
('Administrator','Администратор'),('Cashier','Кассир'),('Manager','Руководитель')
ON CONFLICT(code) DO NOTHING;
INSERT INTO booking_statuses(code,name) VALUES
('New','Новая бронь'),('InProgress','В обработке'),('Closed','Билеты оформлены'),('Cancelled','Отменена')
ON CONFLICT(code) DO NOTHING;
INSERT INTO events(id,name,starts_at) VALUES
(1,'Вечерний спектакль','2027-01-15 19:00+03'),
(2,'Джазовый концерт','2027-01-18 20:00+03'),
(3,'Классический концерт','2027-01-23 18:00+03')
ON CONFLICT(id) DO NOTHING;
INSERT INTO users(id,login,password_hash,role) VALUES
(1,'admin','AQAAAAIAAYagAAAAEOH0jy0bFSieE855daLAH5bhqWyQhmeu3YzNbyXVelRf32sfiu2C53dn1q6pNOEsww==','Administrator'),(2,'cashier','AQAAAAIAAYagAAAAEIPkWc/8VcAv8Pt3/ZV81m6dO9PMPi3EDlh74qjrYv0p6836RcquzMFq1Dp0szh4ig==','Cashier'),
(3,'cashier2','AQAAAAIAAYagAAAAEEMgYd2YimV7bPcDE3/N2z3aEOVUOIuWgKv0wEURi4zGg4Gs+urkd0H2xXTuWIqpCg==','Cashier'),(4,'manager','AQAAAAIAAYagAAAAECmEVtGLg6XFSu6wOyN28fMTVl1t5uUHoeLuf9fcsn0A8JR1alNUz6L8yWWoDaREAQ==','Manager')
ON CONFLICT(id) DO NOTHING;
INSERT INTO bookings(id,number,title,description,event_id,status,created_at,created_by_user_id,assignee_user_id) VALUES
(1,'BR-0001','Бронь на вечер спектакля','Два места рядом на вечернем спектакле.',1,'New','2026-12-01 10:00+03',1,NULL),
(2,'BR-0002','Бронь на джазовый концерт','Один билет, предпочтительно партер.',2,'InProgress','2026-12-02 11:00+03',1,2),
(3,'BR-0003','Бронь на классический концерт','Два билета на классический концерт.',3,'Closed','2026-12-03 12:00+03',1,2),
(4,'BR-0004','Отменённая бронь на спектакль','Посетитель перенёс свой визит.',1,'Cancelled','2026-12-04 13:00+03',1,3)
ON CONFLICT(id) DO NOTHING;
SELECT setval(pg_get_serial_sequence('events','id'), GREATEST((SELECT max(id) FROM events), 99));
SELECT setval(pg_get_serial_sequence('users','id'), GREATEST((SELECT max(id) FROM users), 99));
SELECT setval(pg_get_serial_sequence('bookings','id'), GREATEST((SELECT max(id) FROM bookings), 99));
COMMIT;
