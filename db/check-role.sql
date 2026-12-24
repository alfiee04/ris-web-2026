-- ЛР9. Выполнять отдельно. Несуществующая роль должна дать SQLSTATE 23503.
BEGIN;
UPDATE users SET role='UnknownRole' WHERE id=1;
ROLLBACK;
