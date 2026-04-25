# CandidateFlow.Api

CandidateFlow.Api — небольшой backend-сервис для учета кандидатов и этапов отбора.

Проект сделан как pet-проект для практики .NET backend-разработки: REST API, работа с базой данных, простая бизнес-логика, Swagger и unit-тесты.

## Зачем нужен проект

Сервис помогает отслеживать кандидатов в процессе найма:

- кто только откликнулся;
- кто проходит скрининг;
- кто получил тестовое задание;
- кто приглашен на техническое интервью;
- кто получил offer или был отклонен.

Практическая идея проекта — мини-система для HR/команды разработки, где можно быстро видеть статус кандидатов и оставлять комментарии.

## Стек

- C#
- .NET 8
- ASP.NET Core Minimal API
- Entity Framework Core
- SQLite
- Swagger
- xUnit
- Git / GitHub

## Возможности

- Добавление кандидата
- Просмотр списка кандидатов
- Поиск кандидатов по имени, email, Telegram или вакансии
- Фильтрация по этапу отбора
- Перевод кандидата между этапами
- Валидация допустимых переходов между этапами
- Добавление комментариев к кандидату
- Простая статистика по этапам
- Seed-данные при первом запуске
- Unit-тесты для бизнес-логики переходов

## Этапы отбора

```text
Applied -> Screening -> TestTask -> TechnicalInterview -> Offer
       \             \           \                    \
        -> Rejected   -> Rejected -> Rejected          -> Rejected
```

## Как запустить локально

Нужен установленный .NET SDK 8 или новее.

```bash
git clone https://github.com/YOUR_USERNAME/CandidateFlow.Api.git
cd CandidateFlow.Api
dotnet restore
dotnet run --project CandidateFlow.Api/CandidateFlow.Api.csproj --urls http://localhost:5000
```

После запуска Swagger будет доступен здесь:

```text
http://localhost:5000/swagger
```

Health check:

```text
http://localhost:5000/health
```

При первом запуске рядом с проектом создается SQLite-файл `candidateflow.db` и добавляются тестовые кандидаты.

## Примеры запросов

### Получить всех кандидатов

```http
GET /api/candidates
```

### Найти кандидата

```http
GET /api/candidates?search=ivan
```

### Отфильтровать по этапу

```http
GET /api/candidates?stage=TestTask
```

### Добавить кандидата

```http
POST /api/candidates
Content-Type: application/json

{
  "fullName": "Валерий Шиян",
  "email": "valeriy@example.com",
  "telegram": "@ValeriyShiyan",
  "vacancy": ".NET Developer Intern"
}
```

### Перевести кандидата на следующий этап

```http
PUT /api/candidates/1/stage
Content-Type: application/json

{
  "stage": "TechnicalInterview",
  "comment": "Кандидат успешно справился с тестовым заданием."
}
```

### Добавить комментарий

```http
POST /api/candidates/1/comments
Content-Type: application/json

{
  "text": "Готов уделять стажировке 30+ часов в неделю."
}
```

### Посмотреть статистику

```http
GET /api/stats
```

## Тесты

```bash
dotnet test tests/CandidateFlow.Tests/CandidateFlow.Tests.csproj
```

Тесты проверяют бизнес-логику переходов между этапами отбора.

## Что я отработал в проекте

- Проектирование REST API
- Настройку ASP.NET Core Minimal API
- Работу с Entity Framework Core и SQLite
- Описание модели данных
- Простую бизнес-логику и валидацию
- Работу со Swagger
- Unit-тестирование
- Работу с Git и GitHub

## Что можно улучшить дальше

- Добавить авторизацию
- Добавить PostgreSQL и Docker Compose
- Добавить интеграционные тесты
- Добавить Telegram-бота для напоминаний об интервью
- Добавить пагинацию списка кандидатов
- Добавить логирование действий пользователя
