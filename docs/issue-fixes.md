# Исправления замечаний преподавателя (24.12.2026)

Газизова Дилара Газоявна, ТРИС-1-23. Репозиторий: https://github.com/alfiee04/ris-web-2026.

## Что изменилось

| Issue | Изменение | Проверка |
|---|---|---|
| #1 (1.1) | ФИО, группа и дата подачи в project-proposal.md и lab-01-requirements.md | Открыть оба файла |
| #2 (9.1) | users.password_hash — varchar(256) в SQL, EF и новой миграции | information_schema.columns |
| #3 (9.3) | roles и booking_statuses; FK из users.role и bookings.status | pgAdmin, SQLSTATE 23503 при нарушении FK |
| #4 (10.1) | backend/appsettings.Development.json.example с плейсхолдерами | Открыть файл; нет реальных секретов |
| #5 (11.1) | Настоящие Identity-хеши в seed.sql; при первом рабочем запуске локальная активация через user-secrets | Длина хешей 84, вход с локальным паролем |

Ключи справочников — английские коды, поэтому REST API и интерфейс не пришлось менять. В новой миграции исходная InitialCreate не переписывается: она уже была применена к существующей базе. Актуальная схема получается после применения обеих миграций. Старые активные хеши не обновляются и не сбрасываются. Если в базе неожиданно окажется хеш длиной более 256, миграция завершится ошибкой вместо усечения.

## Как установить исправления на Windows

1. Открыть VS Code, папку `C:\Users\ThundeRobot\Downloads\ris-web-2026-work`. В терминале backend нажать Ctrl+C, чтобы остановить API. Frontend можно не останавливать. В отдельном терминале PowerShell в корне выполнить `git status --short`. Если были собственные изменения, сохранить их отдельно до замены. В pgAdmin по возможности сделать резервную копию antrakt_db: правой кнопкой на базе → Backup → выбрать файл вне репозитория → Backup. Не удалять рабочую БД.
2. Распаковать Antrakt_Issue_Fixes.zip. Скопировать его содержимое (backend, db, docs, README.md, START_HERE.md) **внутрь** ris-web-2026-work, а не создавать вложенный проект. Выбрать замену изменённых файлов. Если Word-отчёт уже оформлен самостоятельно, сохранить его копию и перенести изменённые разделы из исправленного отчёта. Не трогать .git, локальные секреты, .env, базу.
3. В VS Code открыть новый терминал: меню Terminal → New Terminal. Выполнить по очереди:

```powershell
cd "$env:USERPROFILE\Downloads\ris-web-2026-work"
dotnet tool restore
cd backend
dotnet ef database update
dotnet run
```

Ожидается применение NormalizeRolesStatusesAndPasswordHash, сообщение Done, затем Now listening on http://localhost:5000. Если указано No migrations were applied, database already up to date, обновление уже применено. Если есть ошибка — остановиться, не удалять БД и не выполнять повторно schema.sql/seed.sql. Настройки user-secrets уже заданы при первоначальном запуске, новый пароль устанавливать не нужно.

4. Если frontend не запущен, открыть второй терминал:

```powershell
cd "$env:USERPROFILE\Downloads\ris-web-2026-work\frontend"
npm.cmd run dev
```

Открыть http://localhost:5173, войти с прежними логинами и паролем. Проверить карточку брони BR-1001 (id=101), созданной до обновления. Если её не меняли, статус InProgress, кассир id=2. Создать ещё одну тестовую бронь, назначить кассира и перейти в обработку, если нужен повторный показ.

## Проверка в pgAdmin

В pgAdmin раскрыть Servers → PostgreSQL 17 → Databases → antrakt_db → Schemas → public. Правой кнопкой по Tables → Refresh. Должны быть bookings, booking_statuses, events, roles, users и служебная __EFMigrationsHistory. Правой кнопкой по antrakt_db → Query Tool. Открыть db/verify-review-fixes.sql в VS Code, скопировать в Query Tool. Выделять каждый SELECT отдельно и выполнять F5 (Execute). При запуске всех SELECT сразу pgAdmin может отобразить только последний результат.

Ожидаемые результаты: character varying, 256; три роли и четыре статуса; обе строки FK; у четырёх исходных пользователей hash_length=84, identity_v3_format=true; существующая бронь осталась на месте. Не публиковать настоящие хеши и пароли. Для демонстрации FK можно открыть таблицы и Constraints → Foreign Keys. Отрицательные скрипты db/check-role.sql и db/check-status.sql предназначены для отдельной лабораторной базы, не нужны для рабочего запуска.

## Результаты контрольной проверки

На отдельном проверочном стенде с PostgreSQL 17 и .NET 8 успешно выполнены: сборка без ошибок и предупреждений, развёртывание существующей базы с начальной миграцией и сохранение бронирования InProgress и всех ранее активированных хешей, запуск и вход с тем же локальным паролем; развёртывание чистой базы обеими миграциями; применение schema.sql и seed.sql в отдельной БД, проверка обоих FK, активация SQL seed при запуске Development. Серверные ответы 401, 403, 409 подтверждены. Результат — docs/evidence/issue-fixes-results.json. Это проверочный стенд, а не результат запуска этих исправлений на ПК студентки; его нужно повторить на своём компьютере.

## Загрузка в существующий репозиторий

После локальной проверки открыть **новый** PowerShell-терминал (не тот, где работают dotnet run и npm run dev). Выполнить в корне:

```powershell
cd "$env:USERPROFILE\Downloads\ris-web-2026-work"
git status --short
git add README.md START_HERE.md backend db docs
git --no-pager diff --cached --stat
git status --short
```

Просмотреть список (не должно быть .env, секретов, паролей, дампа базы, bin/obj). Затем:

```powershell
git commit -m "Исправления замечаний ЛР1, ЛР9, ЛР10 и ЛР11"
git push origin main
git --no-pager log -1 --oneline
git status
```

Если push отклонён, не выполнять force push; проверить ошибку и согласовать слияние. Открыть GitHub → Code → main; проверить новый коммит, оба документа, schema.sql, seed.sql, новую миграцию и конфигурационный example. В Issues после фактической проверки можно добавить комментарии (не закрывать замечания за преподавателя, если он ещё не подтвердил).

## Варианты комментариев после проверки и push

- #1: «Исправлены данные в docs/project-proposal.md и docs/lab-01-requirements.md: ФИО, группа ТРИС-1-23, фактическая дата подачи.»
- #2: «Тип users.password_hash изменён на varchar(256) в schema.sql и EF Core. Добавлена миграция изменения существующей БД.»
- #3: «Добавлены roles и booking_statuses, внешние ключи users.role и bookings.status. Обновлены schema.sql, seed.sql, миграция и ER-диаграмма. Английские коды API и русские подписи UI сохранены.»
- #4: «Добавлен backend/appsettings.Development.json.example с плейсхолдерами. Фактические настройки передаются через user-secrets.»
- #5: «В seed.sql теперь настоящие ASP.NET Identity-хеши. README описывает активацию через локальный Demo:Password в Development. Открытых паролей в seed нет; действующие хеши при миграции сохраняются.»

Добавить ссылку или хеш фактически отправленного коммита, если требуется преподавателем.
