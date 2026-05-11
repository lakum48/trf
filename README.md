# Практическое занятие №1 — мини веб-служба и конвейер обработки запросов

Служба на **ASP.NET Core 9** (minimal API): каталог **учебных задач** в памяти процесса, три точки доступа и конвейер из трёх middleware.

## Запуск

Требуется установленный [.NET SDK 9](https://dotnet.microsoft.com/download).

```bash
cd Task1Framework
dotnet run --launch-profile http
```

По умолчанию HTTP: `http://localhost:5018`.

Проверки логики и API:

```bash
cd ..
dotnet test
```

Чтобы в консоли видеть **человекочитаемые названия** тестов (через `DisplayName`), запускайте с обычной или повышенной детализацией:

```bash
dotnet test -v n
```

Разделение по практикам (атрибут `Trait("Practice", …)`):

```bash
dotnet test --filter "Practice=1"
dotnet test --filter "Practice=2"
dotnet test --filter "Practice=3"
dotnet test --filter "Practice=4"
```

Если запускать **`dotnet test --filter "Practice=3"`** из папки `ТРФ` **без указания решения/проекта**, MSBuild находит **несколько** тестовых `.dll` и проверяет фильтр в каждой: для Pr2 и Task1 совпадений нет — появляются **предупреждения** вида «Нет тестов, соответствующих фильтру». Это нормально, тесты Pr3 при этом выполняются.

Чтобы **без лишних предупреждений**, используйте один из вариантов:

```bash
dotnet test Practice3.slnf -v n
dotnet test Pr3.ConfigAndSecurity.Tests/Pr3.ConfigAndSecurity.Tests.csproj -v n --filter "Practice=3"
dotnet test Practice4.slnf -v n
```

Команда `dotnet test Task1Framework.sln --filter "Practice=3"` по-прежнему прогоняет **все** тест-проекты из решения, поэтому предупреждения для Pr2/Task1 останутся.

Аналогично для других практик есть **`Practice1.slnf`**, **`Practice2.slnf`**, **`Practice4.slnf`** (в корне `ТРФ`).

Отдельно только один тестовый проект:

```bash
dotnet test Task1Framework.Tests/Task1Framework.Tests.csproj
dotnet test Pr2.ModulesAndDi.Tests/Pr2.ModulesAndDi.Tests.csproj
dotnet test Pr3.ConfigAndSecurity.Tests/Pr3.ConfigAndSecurity.Tests.csproj
dotnet test Pr4.WebDiagnostics.Tests/Pr4.WebDiagnostics.Tests.csproj
```

## Сводная таблица автотестов

Ниже: **за что отвечает** тест и **что считается успехом** (что проверяет `Assert` / ожидаемый HTTP).

### Практика 1 — `Task1Framework.Tests`

| Тест (метод) | За что отвечает | Ожидаемый результат |
|--------------|-----------------|---------------------|
| `Get_list_returns_ok_and_seed` | Рабочий список `GET /api/items` и начальные данные | **200**, JSON-массив не пустой |
| `Post_then_get_roundtrip` | Создание и чтение одной сущности | **201** на POST, тело с `id`; **200** на `GET /api/items/{id}`, те же `id` и `title` |
| `Get_unknown_id_returns_not_found_envelope_with_request_id` | Ошибка «не найдено» в едином формате | **404**, JSON `error.code` = `NOT_FOUND`, непустой `requestId`, заголовок **X-Request-Id** |
| `Post_invalid_returns_validation_error` | Валидация входа при создании | **400**, `error.code` = `VALIDATION_ERROR`, непустой `requestId` |
| `Get_list_supports_sort_and_filter` | Query `sortBy` / `order` / `minHours` | **200**, при обходе списка `estimatedHours` не возрастают (сортировка по убыванию часов) |
| `ValidateCreate_rejects_empty_title` | Правило: непустое название | Список ошибок содержит текст про **пуст**ое значение |
| `ValidateCreate_rejects_negative_hours` | Правило: неотрицательные часы | Список ошибок содержит **отриц** |
| `ValidateCreate_rejects_title_longer_than_max` | Правило: длина названия | Список ошибок **не пуст** |
| `ValidateCreate_accepts_valid_payload` | Корректные данные | Список ошибок **пуст** |

### Практика 2 — `Pr2.ModulesAndDi.Tests`

| Тест (метод) | За что отвечает | Ожидаемый результат |
|--------------|-----------------|---------------------|
| `Порядок_запуска_учитывает_зависимости` | Топологический порядок модулей A→B→C | Имена модулей в порядке **A, B, C** |
| `Отсутствующий_модуль_даёт_понятную_ошибку` | Включён несуществующий модуль | **`ModuleLoadException`**, сообщение содержит **«Модуль не найден»** |
| `Отсутствующая_зависимость_включённых_модулей_даёт_ошибку` | В списке включённых нет требуемой зависимости | **`ModuleLoadException`**, сообщение содержит **«Не хватает»** |
| `Цикл_зависимостей_обнаруживается` | Цикл в графе `Requires` | **`ModuleLoadException`**, сообщение содержит **«циклическая»** |
| `Внедрение_зависимостей_работает` | `InitializeAsync` видит DI | В колбэке **`MarkerService`** из контейнера **не null** |
| `Valid_line_has_no_errors` | Формат строки «название», символ **\|**, «часы» | Список ошибок **пуст** |
| `Rejects_negative_hours` | Часы ≥ 0 | Список ошибок **не пуст** |
| `Rejects_short_title` | Минимальная длина названия | Список ошибок **не пуст** |
| `Rejects_missing_pipe` | Обязателен символ **\|** между частями | Список ошибок **не пуст** |

### Практика 3 — `Pr3.ConfigAndSecurity.Tests`

| Тест (метод) | За что отвечает | Ожидаемый результат |
|--------------|-----------------|---------------------|
| `Приоритет_источников_совпадает_с_Program` | Перекрытие конфигурации (как в `Program`: файл → `PR3_` → CLI) | После `Bind`: `ReadPerMinute` = **30** |
| `Некорректные_настройки_даёт_ошибки_проверки` | `AppOptionsValidator` | **≥ 2** ошибки, одна про **доверенных** |
| `Доверенный_источник_получает_разрешающий_заголовок` | CORS для доверенного `Origin` | **200**, заголовок **Access-Control-Allow-Origin** совпадает с origin |
| `Недоверенный_источник_не_получает_разрешающий_заголовок` | CORS для чужого origin | **200**, заголовка **Access-Control-Allow-Origin** **нет** |
| `Ограничитель_частоты_возвращает_429` | Rate limit на чтение (лимит 2/мин в тесте) | Первые два ответа **200**, третий **429** |
| `Защитные_заголовки_присутствуют` | Security headers middleware | В ответе есть **X-Content-Type-Options**, **X-Frame-Options**, **Cache-Control** |

### Практика 4 — `Pr4.WebDiagnostics.Tests`

| Тест (метод) | За что отвечает | Ожидаемый результат |
|--------------|-----------------|---------------------|
| `Health_returns_ok_and_healthy_text` | Health checks | **200**, тело содержит **Healthy** (без учёта регистра) |
| `Swagger_spec_is_available` | OpenAPI (Swagger) JSON | **200**, `Content-Type` **application/json**, тело содержит **`"openapi"`** |
| `Info_endpoint_returns_payload` | Пример рабочего API-маршрута | **200**, JSON содержит строку **`Pr4.WebDiagnostics`** |

## Эндпоинты

| Метод | Путь | Описание |
|--------|------|----------|
| GET | `/api/items` | Список элементов. Опционально: `sortBy` (`title` \| `hours`), `order` (`asc` \| `desc`), `minHours` |
| GET | `/api/items/{id}` | Один элемент или ошибка `NOT_FOUND` |
| POST | `/api/items` | Создание (`title`, `estimatedHours`). Ошибки валидации: `VALIDATION_ERROR` |

Тело ошибки (единый формат):

```json
{
  "error": {
    "code": "NOT_FOUND",
    "message": "…",
    "requestId": "…"
  }
}
```

Заголовок ответа `X-Request-Id` совпадает с `error.requestId` при ошибках.

## Ручная проверка (консоль, ~2 минуты)

После `dotnet run` в другом терминале (Windows, `curl` из системы):

```bash
curl -s http://localhost:5018/api/items
```

```bash
curl -s -X POST http://localhost:5018/api/items -H "Content-Type: application/json" -d "{\"title\":\"Разбор middleware\",\"estimatedHours\":1.5}"
```

Скопируйте `id` из ответа и подставьте:

```bash
curl -s -i http://localhost:5018/api/items/ЗАМЕНИТЕ-GUID
```

Несуществующий идентификатор:

```bash
curl -s http://localhost:5018/api/items/ffffffff-ffff-ffff-ffff-ffffffffffff
```

Некорректные данные (пустое имя, отрицательные часы):

```bash
curl -s -X POST http://localhost:5018/api/items -H "Content-Type: application/json" -d "{\"title\":\"\",\"estimatedHours\":-1}"
```

В консоли приложения для каждого запроса в журнале (Information) видно: **метод и путь**, **код ответа**, **время обработки в миллисекундах** и **requestId** в тех же строках / связке с `X-Request-Id`.

## Конвейер и маршрутизация (краткое пояснение для отчёта)

1. **`RequestIdMiddleware`** — первый слой: назначает идентификатор запроса (или принимает `X-Request-Id` от клиента), кладёт его в `HttpContext.Items`, пробрасывает в заголовок ответа. Это опорная точка для корреляции логов и поля `requestId` в JSON при ошибках.

2. **`ExceptionHandlingMiddleware`** — оборачивает всё ниже в `try/catch`: необработанные исключения не «рвут» ответ случайным текстом, а превращаются в JSON с кодом `INTERNAL_ERROR` и тем же `requestId`.

3. **`TimingMiddleware`** — оборачивает `await next()` в `try/finally` и **всегда** пишет длительность в журнал, в том числе если глубже произошло исключение (сначала сработает `finally` с замером, затем исключение поймает слой выше).

4. **`RequestResponseLoggingMiddleware`** — журналирует вход (метод, путь, query) и исходящий HTTP-статус после выполнения цепочки.

Порядок регистрации в `Program.cs` выбран так, чтобы **сначала** появился стабильный `requestId`, затем **перехват исключений** охватывал остальную цепочку, внутри которой **замер времени** и **детальный лог** не дублируют друг друга по смыслу: каждый компонент отвечает за одну обязанность (идентификация, ошибки, время, трассировка запрос/ответ). Маршрутизация сгруппирована префиксом `/api/items` — это явный каркас REST без лишних контроллеров.

Хранилище — `ConcurrentDictionary` и отдельный `lock` на операцию добавления, чтобы параллельные `POST` не портили коллекцию.

## Валидация и предметная область

- Название задачи: не пустое, не длиннее `StudyItemValidator.MaxTitleLength` (200) символов.
- `estimatedHours` ≥ 0.

## Экспериментальная часть (наблюдения)

Запустите службу и выполните серию однотипных запросов (например, 10× `GET /api/items`). Сравните значения `elapsedMs` в логах: при работе только в памяти они обычно малы и стабильны; при добавлении сортировки/фильтра (`?sortBy=hours&order=desc`) время может незначительно вырасти на больших списках. Выводы в отчёте лучше опирать на фактические числа из вашего запуска.

## Риски и эксплуатация

- Данные только в памяти: после перезапуска процесса коллекция обнуляется.
- Нет аутентификации и авторизации: для учебного стенда нормально; в бою потребовались бы отдельные механизмы.
- Нет ограничения частоты запросов: уязвимость к злоупотреблениям при публичном доступе.

## Контрольные вопросы (для защиты)

Формулировки из задания — ответы готовьте по своей реализации и эксперименту:

1. Что в работе независимая переменная, что зависимая.
2. Угрозы валидности эксперимента и как их снижали.
3. Что относится к «ядру каркаса», что остаётся на стороне приложения.
4. Типовые ошибки или антипаттерны при реализации.
5. Как изменились бы выводы при увеличении масштаба в 10 раз.

---

# Практическая работа №2 — модули и DI (шаблон GitVerse)

Основано на репозитории [stasnorman/task2_framework](https://gitverse.ru/stasnorman/task2_framework): консольное приложение **Pr2.ModulesAndDi** со своим контейнером `Microsoft.Extensions.DependencyInjection`, загрузкой модулей из сборки и **топологической сортировкой** по полю `Requires`.

## Запуск

```bash
cd Pr2.ModulesAndDi
dotnet run
```

Состав модулей задаётся в `appsettings.json` (массив `Modules`). После успешного прогона рядом с `Pr2.ModulesAndDi.dll` появится файл **`export.txt`** (модуль экспорта).

## Тесты (практика 2)

Из корня папки `ТРФ`:

```bash
dotnet test Pr2.ModulesAndDi.Tests/Pr2.ModulesAndDi.Tests.csproj
dotnet test --filter "Practice=2" -v n
```

Либо `dotnet test` по всему решению `Task1Framework.sln` — выполняются тесты всех **четырёх** практик. Список осмысленных имён тестов см. выше (`-v n`, фильтры `Practice=1` … `Practice=4`).

## Что сделано поверх шаблона

- Проекты переведены на **.NET 9**, `appsettings.json` копируется в выходной каталог.
- Валидация в **ValidationModule** переведена на формат строки каталога **`название|часы`** и класс **`StudyLineValidator`** (согласовано с темой учебных задач из практики 1).
- Добавлены юнит-тесты **`StudyLineValidatorTests`** и тест **`Отсутствующая_зависимость_включённых_модулей_даёт_ошибку`** для `ModuleCatalog`.
- Диаграмма зависимостей модулей: [docs/pr2-modules.md](docs/pr2-modules.md).

---

# Практическая работа №3 — конфигурация и безопасность (шаблон GitVerse)

Основано на [stasnorman/task3_framework](https://gitverse.ru/stasnorman/task3_framework): **Pr3.ConfigAndSecurity** — minimal API с явной цепочкой конфигурации (`appsettings.json` → переменные среды с префиксом **`PR3_`** → командная строка с `--mode`, `--origins`, `--readPerMinute`, `--writePerMinute`), ранней валидацией **`AppOptionsValidator`**, CORS только для **доверенных Origin**, **rate limiting** (политики `read` / `write`), заголовки безопасности и JSON-ошибки через **`ErrorHandlingMiddleware`**.

## Запуск

```bash
cd Pr3.ConfigAndSecurity
dotnet run --launch-profile http
```

По умолчанию: **`http://localhost:5019`**. В `appsettings.json` в `TrustedOrigins` добавлен этот адрес (для запросов из браузера с тем же origin).

Примеры переопределения через среду (префикс `PR3_`, вложенность через `__`):

```text
PR3__App__RateLimits__ReadPerMinute=120
```

## Тесты (практика 3)

```bash
dotnet test Pr3.ConfigAndSecurity.Tests/Pr3.ConfigAndSecurity.Tests.csproj
dotnet test --filter "Practice=3" -v n
```

Интеграционные тесты используют **`Pr3WebAppFactory`**, чтобы подставить свой **`AppOptions`** в DI; политики rate limit читают лимиты из **`RequestServices`** (а не из замыкания на момент первого bind).

## Диаграмма источников конфигурации

[docs/pr3-config.md](docs/pr3-config.md).

---

# Практическая работа №4 — диагностика и документация API

Официальный репозиторий **`task4_framework`** с GitVerse в среде без интерактивной авторизации **не клонировался**, поэтому добавлен проект **`Pr4.WebDiagnostics`** в том же духе: **health checks**, **Swagger (OpenAPI)** и простой служебный маршрут для проверки.

## Запуск

```bash
cd Pr4.WebDiagnostics
dotnet run --launch-profile http
```

По умолчанию: **`http://localhost:5020`**. В браузере: **`/swagger`** (редирект с `/`), **`/health`**, **`/api/info`**.

## Тесты (практика 4)

```bash
dotnet test Practice4.slnf -v n
dotnet test Pr4.WebDiagnostics.Tests/Pr4.WebDiagnostics.Tests.csproj -v n --filter "Practice=4"
```

Кратко о сценариях см. таблицу **«Практика 4»** выше; подробнее: [docs/pr4-diagnostics.md](docs/pr4-diagnostics.md).
