# Лабораторная работа 12 — сквозная сборка
**Цель:** связать Vue, ASP.NET Core и PostgreSQL и проверить три критерия приёмки.
**Ход:** применена миграция, запущен API, клиент в real mode, выполнен вход admin, создание, назначение cashier, второй вход, переход в InProgress. CORS разрешает localhost:5173 с credentials. Проверена запись SQL и перезапуск API.
**Результат:** id=101, number=BR-1001; статус InProgress, assignee_user_id=2. GET после рестарта 200. Гость 401, чужая бронь 403.
![Создание](screens/lab12-created.png)
![Назначение](screens/lab12-assigned.png)
![В работе](screens/lab12-inprogress.png)
См. [приёмку](../acceptance-check.md), [ответы API](../evidence/lab12-results.json), [SQL](../evidence/lab12-sql.json), [дефекты](../known-defects.md).
**Вывод:** клиент, сервер и БД согласованы; одна запись проходит все этапы без ручных правок и не исчезает после рестарта.
