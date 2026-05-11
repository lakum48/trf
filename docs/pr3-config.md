# Практика 3: источники конфигурации и порядок перекрытия

Как в `Program.cs` у **Pr3.ConfigAndSecurity** (снизу вверх — растущий приоритет):

```mermaid
flowchart LR
  subgraph sources["Источники (ранний → поздний)"]
    J["appsettings.json"]
    E["Переменные среды PR3_*"]
    C["Командная строка + switchMappings"]
  end

  J --> E --> C --> V["AppOptionsValidator → AppOptions"]
```

После слияния ключей выполняется **`AppOptionsValidator.Validate`**: при любой ошибке приложение не стартует (`InvalidOperationException`).
