# ClinicApp_Bedin

Учебный проект "Частная клиника". WPF + .NET 8 + PostgreSQL 18.

## Стек

- C# / .NET 8 / WPF
- PostgreSQL (Docker)
- pgAdmin 4 (Docker)
- Npgsql

## Требования

- Windows 11
- Docker Desktop
- Visual Studio 2022 с workload ".NET desktop development"

## Запуск БД

Из папки с `docker-compose.yml`:

```bash
docker compose up -d
```

## pgAdmin

- URL: <http://localhost:5050>
- Логин: `admin@example.com` / `admin`
- Подключение к серверу (Register → Server):
  - Host: `postgres`
  - Port: `5432`
  - Username: `postgres`
  - Password: `postgres`
  - Maintenance DB: `clinic_bedin`

## Строка подключения к БД

```text
Host=localhost;Port=5432;Database=clinic_bedin;Username=clinic_admin_bedin;Password=Kx7mR2vQ9pL4wN8tY3hF6zB1cJ5dS0gA
```

Хранится в `Data/Db.cs`.

## Скрипты БД

- `db/create.sql` - создание 8 таблиц
- `db/seed.sql` - тестовые данные (услуги, врачи, расписание, пользователи)

## Тестовые аккаунты (пароли в открытом виде - учебный проект)

| Логин | Пароль | Роль |
| :--- | :--- | :--- |
| `patient1` | `Patient123!` | `patient` |
| `patient2` | `Patient123!` | `patient` |
| `admin` | `Admin123!` | `admin` |

## Структура проекта

```text
Assets/Images/  фото услуг и врачей
Data/Db.cs   подключение к PostgreSQL
Models/    User
Services/   AuthService
Views/    LoginWindowBedin, RegisterWindowBedin, MainWindowBedin
db/     create.sql, seed.sql
```

## Что реализовано

- День 1: БД (8 таблиц), seed, тест подключения
- День 2: модели, `AuthService`, окна авторизации и регистрации, главное окно с шапкой, валидация полей, единый стиль кнопок в `App.xaml`

## Запуск приложения

1. `docker compose up -d`
2. Открыть `ClinicApp_Bedin.sln` в VS
3. F5
