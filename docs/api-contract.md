# ЛР2. Контракт REST API

Base URL: http://localhost:5000. JSON, camelCase. Ресурс: Booking. Контракт ЛР2 реализован к ЛР12; ниже приведён итоговый интерфейс.

| Метод и путь | Тело | Успех | Ошибки |
|---|---|---|---|
| GET /api/bookings | — | 200, массив (включая []) | 401 |
| GET /api/bookings/{id} | — | 200, объект | 401, 403, 404 |
| POST /api/bookings | title, eventId, description | 201, объект, Location | 400, 401, 403 |
| PATCH /api/bookings/{id}/assignee | assigneeUserId | 200, изменённый объект | 400, 401, 403, 404, 409 |
| PATCH /api/bookings/{id}/status | status | 200, изменённый объект | 400, 401, 403, 404, 409 |

GET списка возвращает только доступные роли записи. При отсутствии доступных броней — [] и 200. POST разрешён администратору, назначение — только администратору для New; статус меняет только назначенный кассир. 409 — недопустимый переход или попытка назначения не в New. 400 — неверные поля/несуществующий справочник или недопустимый код. DELETE отсутствует.

## POST /api/bookings

```json
{"title":"Бронь на джазовый вечер","eventId":2,"description":"Два билета, места рядом в партере."}
```

Ответ 201 Created, Location: /api/bookings/100:

```json
{"id":100,"number":"BR-1000","title":"Бронь на джазовый вечер","eventId":2,"description":"Два билета, места рядом в партере.","status":"New","createdAt":"2026-12-24T00:21:24Z","createdByUserId":1,"assigneeUserId":null}
```

id, number, status и createdByUserId назначает сервер; исполнитель отсутствует при создании.

## PATCH назначения и статуса

Назначение (ответ 200, assigneeUserId=2, status New):

```json
{"assigneeUserId":2}
```

Затем отдельный PATCH /api/bookings/100/status:

```json
{"status":"InProgress"}
```

Ответ 200 — тот же объект, assigneeUserId=2, status InProgress.

Пример ошибки 400:

```json
{"title":"Название должно содержать 5–80 символов.","status":400}
```

404 — бронь не найдена; 403 — недостаточно прав; 409 — конфликт состояния. В ЛР6 клиент позволяет тестировать 400, 500 и отсутствие связи независимо от готовности API.

## Вход и справочники (ЛР11–12)

| Метод и путь | Ответ |
|---|---|
| POST /api/auth/login | 200 и cookie; 401 при неверных данных |
| GET /api/auth/me | 200 сведения о сессии, 401 без входа |
| POST /api/auth/logout | 204, закрытие сессии |
| GET /api/events | 200, справочник, 401 без входа |
| GET /api/users/cashiers | 200 администратору, 401/403 |

Ошибки логики возвращаются как ProblemDetails (title/status); валидация JSON средствами ASP.NET Core может возвращать errors.
