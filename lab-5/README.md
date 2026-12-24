# Лобораторная работа №5. Машина состояний

## Описание проекта

Это маленькая 3D-сцена на **Godot 4.7** и **C#**. В ней есть игрок и враг (две капсулы).
Враг сам решает, что ему делать: ходит по кругу, гонится за игроком, бьёт его, убегает,
лечится или умирает.

Всё это сделано через паттерн «Состояние» (State): каждое поведение лежит в отдельном
классе.

## Управление

| Действие | Клавиши |
|---|---|
| Движение | `W` `A` `S` `D` или стрелки |
| Удар | `Пробел` |

Удар достаёт, только если враг стоит рядом (до 2.5 м).

## Запуск проекта

1. Установить Godot 4.7 (.NET версию) и .NET SDK.
2. Открыть `project.godot`.
3. Нажать **Build** (молоток справа вверху).
4. Запустить сцену `Main.tscn` клавишей `F5`.

## Структура проекта

```
res://
├── scenes/
│   ├── Main.tscn          # главная сцена
│   ├── Player.tscn        # игрок
│   └── Enemy.tscn         # враг и его состояния
├── scripts/
│   ├── Player.cs
│   ├── Enemy.cs
│   ├── Health.cs
│   ├── StateMachine.cs
│   ├── State.cs
│   ├── PatrolState.cs
│   ├── ChaseState.cs
│   ├── AttackState.cs
│   ├── RetreatState.cs
│   ├── RecoverState.cs
│   └── DeadState.cs
└── README.md
```

## Структура сцен

```
Main (Node3D)
├── Floor                  # пол
├── Camera3D               # камера сверху
├── DirectionalLight3D     # свет
├── Player                 # экземпляр Player.tscn
└── Enemy                  # экземпляр Enemy.tscn
```

```
Player (CharacterBody3D)
├── Mesh
├── CollisionShape3D
├── Label3D                # HP игрока
└── Health
```

```
Enemy (CharacterBody3D)
├── Mesh
├── CollisionShape3D
├── Label3D                # состояние и HP
├── Health
└── StateMachine
    ├── PatrolState
    ├── ChaseState
    ├── AttackState
    ├── RetreatState
    ├── RecoverState
    └── DeadState
```

## Классы

| Класс | Что делает |
|---|---|
| `StateMachine` | Хранит текущее состояние и переключает его, когда состояние об этом просит |
| `State` | Базовый абстрактный класс: `Enter()`, `Process()`, `Exit()` |
| `Enemy` | Умеет двигаться и менять цвет, но сам ничего не решает |
| `Player` | Движение и удар |
| `Health` | Здоровье (используется и игроком, и врагом) |

## Состояния врага

| Состояние | Цвет | Что делает враг |
|---|---|---|
| `PatrolState` | зелёный | ходит по четырём точкам вокруг места появления |
| `ChaseState` | жёлтый | бежит за игроком |
| `AttackState` | красный | раз в секунду наносит 10 урона |
| `RetreatState` | синий | убегает от игрока |
| `RecoverState` | голубой | стоит и лечится (15 HP в секунду) |
| `DeadState` | чёрный | лежит 3 секунды и возрождается |

## UML-диаграмма классов

```mermaid
classDiagram
    class State {
        <<abstract>>
        +Color StateColor
        +Initialize(StateMachine)
        +Enter()
        +Process(double)*
        +Exit()
        #TryDie() bool
    }
    class StateMachine {
        +Enemy Entity
        +State InitialState
        +State CurrentState
        +ChangeState~T~()
    }
    class Enemy {
        +Player Target
        +MoveTowards()
        +MoveAway()
        +Stop()
        +SetAppearance()
    }
    class Player {
        +Enemy Target
        -Attack()
    }
    class Health {
        +float Current
        +TakeDamage()
        +Heal()
        +Restore()
    }

    State <|-- PatrolState
    State <|-- ChaseState
    State <|-- AttackState
    State <|-- RetreatState
    State <|-- RecoverState
    State <|-- DeadState
    StateMachine o-- State
    State --> StateMachine
    StateMachine --> Enemy
    Enemy --> Health
    Player --> Health
    Enemy --> Player
    Player --> Enemy
```

## Диаграмма переходов

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: игрок ближе 7
    Chase --> Patrol: игрок дальше 10
    Chase --> Attack: игрок ближе 3
    Attack --> Chase: игрок дальше 3.5
    Chase --> Retreat: HP 35% или меньше
    Attack --> Retreat: HP 35% или меньше
    Retreat --> Recover: игрок дальше 9 или прошло 3 с
    Recover --> Retreat: игрок ближе 3 (после 1.5 с)
    Recover --> Chase: HP от 80%, игрок ближе 7
    Recover --> Patrol: HP от 80%, игрок дальше 7
    Patrol --> Dead: HP = 0
    Chase --> Dead: HP = 0
    Attack --> Dead: HP = 0
    Retreat --> Dead: HP = 0
    Recover --> Dead: HP = 0
    Dead --> Patrol: через 3 с
```

## Как это работает

- `StateMachine` каждый физический кадр вызывает `Process()` у текущего состояния.
- Состояние само проверяет условия и вызывает `ChangeState<...>()`.
- При смене сначала вызывается `Exit()` старого состояния, потом `Enter()` нового.
- Чтобы добавить новое поведение, нужно создать новый класс от `State`, добавить узел в
  `StateMachine` и прописать переход в него.
- Враг не застревает в отступлении, потому что там есть таймер на 3 секунды.

## Как проверить

1. Запустить игру и не подходить: враг зелёный, патрулирует.
2. Подойти: враг становится жёлтым, потом красным, у игрока убывает HP.
3. Отойти дальше 10 м: враг возвращается к патрулю.
4. Ударить 4 раза: враг синеет и убегает, потом лечится (голубой).
5. Догнать и добить: враг чернеет и через 3 секунды возрождается.


## Автор

Осокина Екатерина Алексеевна 562035
