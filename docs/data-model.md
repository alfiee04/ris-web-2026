# ЛР2. Модель данных

| Термин курса | Сущность проекта |
|---|---|
| Ticket | Booking (бронирование) |
| Site | Event (мероприятие) |
| User | User (сотрудник) |

```mermaid
erDiagram
  ROLE ||--o{ USER : "определяет роль"
  BOOKING_STATUS ||--o{ BOOKING : "определяет статус"
  EVENT ||--o{ BOOKING : "относится к"
  USER ||--o{ BOOKING : "создаёт"
  USER o|--o{ BOOKING : "назначен"
  ROLE {
    string code PK
    string name
  }
  BOOKING_STATUS {
    string code PK
    string name
  }
  EVENT {
    int id PK
    string name
    timestamp startsAt
  }
  USER {
    int id PK
    string login UK
    string passwordHash
    string role FK
  }
  BOOKING {
    int id PK
    string number UK
    string title
    string description
    string status FK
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
| Booking.status | varchar(20) | NOT NULL, FK → BookingStatus.code |
| Booking.eventId | integer | FK → Event.id, NOT NULL |
| Booking.createdByUserId | integer | FK → User.id, NOT NULL |
| Booking.assigneeUserId | integer | FK → User.id, NULL до назначения |
| Event.id | integer | PK |
| Event.name | varchar(150) | NOT NULL |
| Event.startsAt | timestamptz | NOT NULL |
| User.id | integer | PK |
| User.login | varchar(80) | UNIQUE, NOT NULL |
| User.passwordHash | varchar(256) | NOT NULL, не открытый пароль |
| User.role | varchar(20) | NOT NULL, FK → Role.code |
| Role.code | varchar(20) | PK: Administrator, Cashier, Manager |
| Role.name | varchar(80) | NOT NULL, русское наименование |
| BookingStatus.code | varchar(20) | PK: New, InProgress, Closed, Cancelled |
| BookingStatus.name | varchar(80) | NOT NULL, русское наименование |

Связи: Event 1:N Booking; User 1:N Booking как создатель; User 0..1:N Booking как назначенный исполнитель (одна бронь имеет не более одного кассира, кассир — много броней). Новая бронь допускает NULL в assigneeUserId. Role 1:N User по коду; BookingStatus 1:N Booking по коду. Удаление используемых справочных значений запрещено FK (ON DELETE RESTRICT). Человек использует number; API использует id записи и английские коды справочников.

**Проверка 3НФ.** Поля атомарны (1НФ). Первичные ключи простые, частичных зависимостей нет (2НФ). Неключевые поля зависят от ключа, а не от других неключевых полей (3НФ): имя мероприятия хранится в Event, логин в User, расшифровки ролей и статусов в Role и BookingStatus; Booking хранит числовые и кодовые внешние ключи. Переименование события изменяет одну строку, а не каждую бронь. number является альтернативным уникальным ключом.

Допустимые переходы: New → InProgress или Cancelled, InProgress → Closed или Cancelled. Closed и Cancelled — конечные. Назначение не меняет статус. Удаление не предусмотрено.

По замечанию преподавателя от 24.12.2026 ролевая принадлежность и состояние нормализованы отдельными справочниками. Предыдущие CHECK для списков допустимых кодов заменены FK; CHECK длины строк сохранены. Правила переходов в сервисе не изменены.
