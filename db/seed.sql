-- ЛР9. В отдельной базе antrakt_sql; '!' означает отключённую учётную запись.
-- Рабочие учётные записи создаёт ASP.NET Identity PasswordHasher при запуске API.
BEGIN;
INSERT INTO events(id,name,starts_at) VALUES
(1,'Вечерний спектакль','2027-01-15 19:00+03'),
(2,'Джазовый концерт','2027-01-18 20:00+03'),
(3,'Классический концерт','2027-01-23 18:00+03')
ON CONFLICT(id) DO NOTHING;
INSERT INTO users(id,login,password_hash,role) VALUES
(1,'admin','!','Administrator'),(2,'cashier','!','Cashier'),
(3,'cashier2','!','Cashier'),(4,'manager','!','Manager')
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
