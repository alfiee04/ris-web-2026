# Антракт — веб-платформа продажи и бронирования билетов

**Тема:** Разработка веб-платформы продажи и бронирования билетов для театра, музея или концертной площадки.  
**Студент:** [Газизова Дилара Гаязовна] · **Группа:** [ТРИС-1-23] · 2026/2027.

Учебная web-ИС билетного отдела вымышленной концертной площадки «Антракт». Администратор принимает заявку и назначает кассира; кассир обрабатывает свою бронь; руководитель просматривает общий журнал. Реальных платежей и выбора конкретных мест нет.

## Технологии и запуск

Vue 3, Vite, JavaScript, Vue Router; ASP.NET Core/.NET SDK 8, Entity Framework Core 8, Npgsql; PostgreSQL (проверено на 17.12); Node.js 20+ (рекомендуется 22 LTS), npm, Git.

1. В pgAdmin создайте пустую БД `antrakt_db` на localhost:5432. SQL из db предназначен для отдельной лабораторной БД, не выполняйте его в базе миграций.
2. Из корня репозитория в PowerShell:

~~~powershell
dotnet tool restore
cd backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=antrakt_db;Username=postgres;Password=ВАШ_ПАРОЛЬ_POSTGRES"
dotnet user-secrets set "Demo:Password" "ВАШ_ЛОКАЛЬНЫЙ_ПАРОЛЬ_ОТ_8_СИМВОЛОВ"
dotnet ef database update
dotnet run
~~~

3. Во втором терминале в корне репозитория:

~~~powershell
cd frontend
Copy-Item .env.example .env
npm.cmd ci
npm.cmd run dev
~~~

Откройте **http://localhost:5173**. API — http://localhost:5000, Swagger — http://localhost:5000/swagger, liveness — http://localhost:5000/health. PostgreSQL — 5432. Используйте именно localhost, не 127.0.0.1. Frontend должен иметь `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`. Не используйте Live Server.

Пароль Demo:Password задаётся до первого запуска, одинаковый для четырёх тестовых аккаунтов; в БД остаются хеши. Логины: admin (Administrator), cashier и cashier2 (Cashier), manager (Manager). Пароль не публикуется. После первого запуска изменение user-secret не меняет уже хешированные пароли.

## Проверка

Войдите admin → создайте бронь → запишите id/number → назначьте cashier → выйдите → войдите cashier → откройте ту же бронь → переведите в InProgress. В pgAdmin проверьте:

~~~sql
SELECT id, number, title, status, assignee_user_id
FROM bookings ORDER BY id DESC;
~~~

Перезапустите API и вновь откройте карточку; данные должны совпасть. Проверки: без входа POST 401, другой кассир получает 403 на чужую карточку, недопустимый переход 409. Тесты: `cd frontend; npm.cmd test; npm.cmd run build`; `cd backend; dotnet build` (из корня). Postman: импортируйте docs/api-collection/bookings-final.postman_collection.json, задайте локальную переменную demoPassword и запустите в указанном порядке.

## Артефакты

- [Подробная инструкция для Windows, Git и сдачи](START_HERE.md)
- [Заявка на тему](docs/project-proposal.md), [требования](docs/lab-01-requirements.md)
- [Архитектура](docs/architecture.md), [модель](docs/data-model.md), [API](docs/api-contract.md), [трассировка](docs/requirements-matrix.md)
- [Роли](docs/role-matrix.md), [приёмка](docs/acceptance-check.md), [ограничения и дефекты](docs/known-defects.md)
- [Предзащита](docs/predefense-check.md), [подготовка к защите](docs/DEFENSE.md)
- [Пояснительная записка](docs/kursovaya-zapiska.md)
- [Отчёты ЛР2–13](docs/reports/), [результаты проверок](docs/evidence/), [SQL](db/), [миграции](backend/Migrations/).
- История учебных этапов в исходном архиве: теги lab-00…lab-13.

Ограничения: учебный локальный контур HTTP, общие демонстрационные пароли задаются пользователем, нет интеграции с оплатой, выбора места и публичной регистрации. См. known-defects.md.
