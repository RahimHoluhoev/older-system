# Order System — Контейнеризация приложения на .NET 8 и PostgreSQL

Учебный проект по контейнеризации веб-сервиса управления заказами и его запуску совместно с реляционной базой данных PostgreSQL через Docker Compose.

## Назначение сервисов и инструменты
* **app (`order_app`)** — веб-сервис на C# (.NET 8 Minimal API), принимающий HTTP-запросы для создания и просмотра заказов.
* **db (`postgres_db`)** — база данных PostgreSQL 16 для хранения заказов в постоянном томе `db_data`.
* **Инструменты:** Git, GitHub, Docker Engine / Docker Desktop, Docker Compose, Ubuntu (WSL), curl.

## Настройки окружения (учебные)
* Внешний и внутренний порт приложения: `8080:8080`
* Строка подключения `DATABASE_URL`: `Host=db;Port=5432;Database=app;Username=postgres;Password=1234`

## Команды сборки, запуска и управления
```bash
# Сборка образа и запуск всех сервисов
docker compose up --build -d

# Проверка статуса контейнеров
docker compose ps

# Просмотр логов работы
docker compose logs -f

# Остановка и удаление контейнеров (с сохранением данных в томе db_data)
docker compose down
```

## Проверка работы (с хоста и из контейнера)
```bash
# Проверка доступности сервиса с хоста
curl http://localhost:8080/

# Создание заказа и чтение из PostgreSQL
curl -X POST http://localhost:8080/orders -H "Content-Type: application/json" -d '{"product": "Laptop", "amount": 75000}'
curl http://localhost:8080/orders

# Проверка внутри Docker-сети из контейнера
docker compose exec app curl -s http://localhost:8080/
```
