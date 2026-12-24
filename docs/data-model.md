# ЛР2. Модель данных

| Термин курса | Сущность проекта |
|---|---|
| Ticket | Booking (бронирование) |
| Site | Event (мероприятие) |
| User | User (сотрудник) |

```mermaid
erDiagram
  EVENT ||--o{ BOOKING : "относится к"
  USER ||--o{ BOOKING : "создаёт"
  USER o|--o{ BOOKING : "назначен"
  EVENT {
    int id PK
    string name
    timestamp startsAt
  }
  USER {
    int id PK
    string login UK
    string passwordHash
    string role
  }
  BOOKING {
    int id PK
    string number UK
    string title
    string description
    string status
    timestamp createdAt
    int eventId FK
    int createdByUserId FK
    int assigneeUserId FK
  }
```

| Атрибут | Тип | Ограничение |
|---|---|---|
| Booking.id | integer | PK, уникальный системный идентификатор |
| Booking.number | varchar(20) | NOT NULL, UNIQUE, человеческий номер |
| Booking.title | varchar(80) | NOT NULL, 5–80 после trim |
| Booking.description | varchar(500) | NOT NULL, 10–500 после trim |
| Booking.createdAt | timestamptz | NOT NULL, время создания (UTC) |
| Booking.status | varchar(20) | NOT NULL, New/InProgress/Closed/Cancelled |
| Booking.eventId | integer | FK → Event.id, NOT NULL |
| Booking.createdByUserId | integer | FK → User.id, NOT NULL |
| Booking.assigneeUserId | integer | FK → User.id, NULL до назначения |
| Event.id | integer | PK |
| Event.name | varchar(150) | NOT NULL |
| Event.startsAt | timestamptz | NOT NULL |
| User.id | integer | PK |
| User.login | varchar(80) | UNIQUE, NOT NULL |
| User.passwordHash | text | NOT NULL, не открытый пароль |
| User.role | varchar(20) | Administrator/Cashier/Manager |

Связи: Event 1:N Booking; User 1:N Booking как создатель; User 0..1:N Booking как назначенный исполнитель (одна бронь имеет не более одного кассира, кассир — много броней). Новая бронь допускает NULL в assigneeUserId. Человек использует number, API и связи используют id.

**Проверка 3НФ.** Поля атомарны (1НФ). Первичные ключи простые, частичных зависимостей нет (2НФ). Неключевые поля зависят от ключа, а не от других неключевых полей (3НФ): имя мероприятия хранится в Event, логин и роль в User; Booking хранит только числовые ссылки. Переименование события изменяет одну строку, а не каждую бронь. number является альтернативным уникальным ключом.

Допустимые переходы: New → InProgress или Cancelled, InProgress → Closed или Cancelled. Closed и Cancelled — конечные. Назначение не меняет статус. Удаление не предусмотрено.
