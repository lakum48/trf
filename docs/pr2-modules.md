# Практика 2: модули и зависимости

Граф объявленных зависимостей `Requires` (рёбра направлены от требуемого модуля к зависимому — так же, как в алгоритме Кана в `ModuleCatalog`).

Стрелка **A → B** означает: модуль **B** объявляет зависимость от **A** (сначала выполняется/регистрируется **A**).

```mermaid
flowchart BT
  Core((Core))
  Logging[Logging]
  Validation[Validation]
  Export[Export]
  Report[Report]

  Core --> Logging
  Core --> Validation
  Core --> Export
  Validation --> Export
  Export --> Report
  Core --> Report
```

Порядок регистрации сервисов и вызова `InitializeAsync` совпадает с топологическим порядком включённых модулей из `appsettings.json`.
