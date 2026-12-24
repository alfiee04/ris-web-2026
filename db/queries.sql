-- Новые брони, от последних к ранним.
SELECT number,title,status,created_at FROM bookings WHERE status='New' ORDER BY created_at DESC;
-- Мероприятие хранится один раз в справочнике.
SELECT b.number,b.title,e.name AS event_name,b.status
FROM bookings b JOIN events e ON e.id=b.event_id ORDER BY b.created_at DESC;
-- Все четыре статуса представлены seed-данными.
SELECT s.code,s.name,count(b.id) AS count
FROM booking_statuses s LEFT JOIN bookings b ON b.status=s.code
GROUP BY s.code,s.name ORDER BY s.code;
-- Ответственный и номер в одной выборке.
SELECT b.id,b.number,b.status,u.login AS cashier FROM bookings b
LEFT JOIN users u ON u.id=b.assignee_user_id ORDER BY b.id;

-- Роли сотрудников (FK):
SELECT u.id,u.login,r.code AS role,r.name AS role_name FROM users u JOIN roles r ON r.code=u.role ORDER BY u.id;
-- Статусы из справочника (FK):
SELECT b.number,s.code AS status,s.name AS status_name FROM bookings b JOIN booking_statuses s ON s.code=b.status ORDER BY b.id;
