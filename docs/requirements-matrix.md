# ЛР2. Матрица трассируемости

| Критерий ЛР1 | Требование | Сущность или поле | Запрос | Проверка |
|---|---|---|---|---|
| 1. Создать бронь | ФТ-3, ФТ-4 | Booking, title, eventId, description, id, number, status | POST /api/bookings | 201, New, номер и пустой исполнитель; 400 для невалидных данных |
| 2. Назначить кассира | ФТ-5 | Booking.assigneeUserId → User.id | PATCH /api/bookings/{id}/assignee | 200; кассир назначен, New сохранён |
| 3. Перевести в работу | ФТ-6, ФТ-10 | Booking.status, assigneeUserId | PATCH /api/bookings/{id}/status | 200 и InProgress для назначенного; 403 для чужого |
