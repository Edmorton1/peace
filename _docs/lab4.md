# Диаграмма последовательностей системных функций.

## Ввести данные

```mermaid
%%{init: {'sequence': {'mirrorActors': false}}}%%
sequenceDiagram
    actor ИностранныйГражданин
    participant AppController
    participant AppService
    participant FormRepository
    ИностранныйГражданин->>AppController: SaveForm(formData)
    AppController->>AppService: Validate(formData)

    alt ФИО пустое, тип договора неверный или дата патента некорректна
        AppService-->>AppController: ArgumentException
        AppController-->>ИностранныйГражданин: Ошибка проверки данных, завершить сохранение
    end

    AppService-->>AppController: Проверка завершена
    AppController->>AppController: formData.FullName =<br/>formData.FullName.Trim()
    opt Патента нет
        AppController->>AppController: formData.Patent.IssueDate = null
    end
    AppController->>FormRepository: Save(formData)
    FormRepository->>FormRepository: form = formData
    FormRepository-->>AppController: Сохранение завершено
    AppController-->>ИностранныйГражданин: Анкета сохранена
```

## Открыть дорожную карту

```mermaid
%%{init: {'sequence': {'mirrorActors': false}}}%%
sequenceDiagram
    actor ИностранныйГражданин
    participant AppController
    participant FormRepository
    participant AppService
    participant RoadMap
    participant StepRepository
    participant Step
    ИностранныйГражданин->>AppController: openRoadMap()
    AppController->>FormRepository: Get()
    FormRepository-->>AppController: return form

    alt Анкета не заполнена
        AppController-->>ИностранныйГражданин: form Error
    end

    AppController->>AppService: CreateRoadmap(userForm)
    AppService->>RoadMap: new RoadMap(), Form = formData
    AppService->>AppService: createSteps(userForm)
    AppService->>StepRepository: GetRules()
    StepRepository-->>AppService: rules
    loop Для каждого шага
        AppService->>StepRepository: Filter(rule, userForm)
        StepRepository-->>AppService: true/false
        AppService->>StepRepository: DateCalc(rule, userForm)
        StepRepository-->>AppService: deadline
        AppService->>Step: new Step(description, deadline)
        Step-->>AppService: step
        AppService->>AppService: steps.Add(step)
    end
    AppService->>AppService: Упорядочить steps по Deadline
    AppService->>RoadMap: Steps = steps
    AppService-->>AppController: roadmap
    AppController-->>ИностранныйГражданин: roadmap
```
