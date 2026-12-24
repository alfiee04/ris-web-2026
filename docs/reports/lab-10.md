# ЛР10. EF Core и сохранение
AppDbContext явно отображает Id → id, EventId → event_id, CreatedAt → created_at, AssigneeUserId → assignee_user_id. Npgsql связывает ASP.NET и PostgreSQL. Миграция InitialCreate и snapshot находятся в backend/Migrations; номер формируется последовательностью БД. BookingService теперь scoped, хранение выполняет SaveChangesAsync. Два PATCH используют concurrency tokens status и assignee_user_id, чтобы конфликт параллельной правки дал 409.
Строка подключения берётся из ConnectionStrings:Default (user-secrets); в Git не хранится. Для ЛР9 используйте отдельную БД antrakt_sql; для EF — чистую antrakt_db.
Проверка: POST → сохранить id и number → остановить API → запустить → GET и SQL по тому же id.
