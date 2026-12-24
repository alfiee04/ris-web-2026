-- Отдельная отрицательная проверка ЛР9. Вставка должна завершиться ошибкой CHECK.
BEGIN;
INSERT INTO bookings(title,description,event_id,status,created_by_user_id)
VALUES ('Проверка статуса','Проверка запрещённого статуса',1,'Done',1);
ROLLBACK;
