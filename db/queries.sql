-- Новые брони, от последних к ранним.
SELECT number,title,status,created_at FROM bookings WHERE status='New' ORDER BY created_at DESC;
-- Мероприятие хранится один раз в справочнике.
SELECT b.number,b.title,e.name AS event_name,b.status
FROM bookings b JOIN events e ON e.id=b.event_id ORDER BY b.created_at DESC;
-- Все четыре статуса представлены seed-данными.
SELECT status,count(*) AS count FROM bookings GROUP BY status ORDER BY status;
-- Ответственный и номер в одной выборке.
SELECT b.id,b.number,b.status,u.login AS cashier FROM bookings b
LEFT JOIN users u ON u.id=b.assignee_user_id ORDER BY b.id;
