# Создание диаграмм классов проектирования

```mermaid
classDiagram
    direction TB

    class AppController {
        -repository: FormRepository
        +AppController(repository: FormRepository, service: AppService)
        +GetForm() Form?
        +SaveForm(formData: Form)
        +OpenRoadmap() RoadMap
    }

    class AppService {
        +Validate(formData: Form)$
        +CreateRoadmap(formData: Form) RoadMap
        -CreateSteps(formData: Form) Step Collection
    }

    class FormRepository {
        -form: Form?
        +Get() Form?
        +Save(formData: Form)
    }

    class Form {
        +FullName: String
        +Patent: Patent
        +Contract: Contract
    }

    class Patent {
        +HasPatent: Boolean
        +IssueDate: Date?
    }

    class Contract {
        +Type: ContractType
        +HasContract: Boolean
    }

    class ContractType {
        <<enumeration>>
        None
        Employment
        CivilLaw
    }

    class RoadMap {
        +Form: Form
        +Steps: Step Collection
    }

    class StepRepository {
        -Rules: StepRule[]$
        +GetRules() StepRule Collection
        +Filter(rule: StepRule, formData: Form) Boolean
        +DateCalc(rule: StepRule, formData: Form) Date?
    }

    class StepRule {
        +Offset: Date → Date
        +Description: String
        +Filter: Form → Boolean
    }

    class Step {
        +Description: String
        +Deadline: Date?
    }


    AppController --> FormRepository
    AppController --> AppService
    AppService ..> Form
    AppService ..> RoadMap
    AppService ..> StepRepository
    AppService ..> Step
    StepRepository ..> Form
    StepRepository --> StepRule

    FormRepository --> Form
    Form --> Patent
    Form --> Contract
    Contract --> ContractType
    RoadMap --> Form
    RoadMap *-- Step
```
