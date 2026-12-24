# Матрица прав (ЛР11)
| Действие | Administrator | Cashier | Manager | Гость |
|---|---|---|---|---|
| GET /api/bookings | Все | Только назначенные ему | Все | 401 |
| GET /api/bookings/{id} | Да | Своя; чужая 403 | Да | 401 |
| POST /api/bookings | 201 | 403 | 403 | 401 |
| PATCH /api/bookings/{id}/assignee | 200 для New | 403 | 403 | 401 |
| PATCH /api/bookings/{id}/status | 403 | 200 для своей, 403 для чужой | 403 | 401 |
| GET /api/events | Да | Да | Да | 401 |
| GET /api/users/cashiers | Да | 403 | 403 | 401 |
| POST /api/auth/login | 200 при верных данных | 200 | 200 | 200 при верных данных |
Коды ролей проверяются атрибутами Authorize, принадлежность записи — в BookingService.Find. Пароли хешируются PasswordHasher<User> при первом запуске Development. Cookie HttpOnly, SameSite Strict; CORS credentials только для localhost:5173, проверка Origin для изменения. Не используется v-html для данных пользователя.

Коды ролей хранятся в таблице roles (PK code), users.role — внешний ключ. Статусы аналогично хранятся в booking_statuses, bookings.status — FK. REST и роли интерфейса не изменены.
