# Cube Survival

A small 3D Unity game. You move the blue cube with WASD or the arrow keys. Red cubes are traps that hurt you, green cubes heal you, and yellow cubes give you a shield that takes damage before your health does. When your health reaches 0, the game is over.

## How to run
1. Open the project with Unity 6000.6.12f1.
2. Open the scene `Assets/Scenes/Main.unity` and press Play.
3. Health, shield and item messages are shown in the Console window.

## OOP Map
All scripts are in `Assets/Scripts/`.

| # | Checklist item | File / class | Where | Concept |
|---|---|---|---|---|
| 1 | All fields private or protected | All classes | For example `health` and `shield` in `PlayerController`, `amount` in `Interactable` | Encapsulation |
| 1 | 2 properties with a guard in the setter | `PlayerController.cs` / `PlayerController` | `Health` (0 to max health), `Shield` (0 to max shield) | Encapsulation, properties |
| 2 | Normal C# class with a constructor | `PlayerStats.cs` / `PlayerStats` | Created with `new` in `PlayerController.Start()` | Class, object, constructor |
| 3 | 1 base class | `Interactable.cs` / `Interactable` | The touch code is written once here | Inheritance |
| 3 | 3 child classes | `Trap.cs` / `Trap`, `HealthPotion.cs` / `HealthPotion`, `ShieldPickup.cs` / `ShieldPickup` | Each one inherits from `Interactable` | Inheritance |
| 4 | Virtual / override method | `Interactable.cs` / `Interactable` and the 3 child classes | `Describe()` is virtual in the base class, the children override it and use `base.Describe()` | Method overriding |
| 4 | Called through a list of the base type | `GameManager.cs` / `GameManager` | `List<Interactable> items`, `foreach` loop in `Start()` | Polymorphism |
| 5 | Abstract base class and abstract method | `Interactable.cs` / `Interactable` | `Apply(PlayerController player)` is abstract, every child must write it | Abstraction |
| 5 | Interface used in 2 classes | `IDescribable.cs` / `IDescribable` | Used by `Interactable` and `PlayerController` | Interface |
| 6 | At least 6 classes | 7 classes and 1 interface | See the list below | One job for each class |

## Classes
- `PlayerController`: moves the player and keeps health and shield
- `PlayerStats`: holds the player's name, max health and speed
- `Interactable`: abstract base class for everything the player can touch
- `Trap`: damages the player
- `HealthPotion`: heals the player
- `ShieldPickup`: gives the player a shield
- `GameManager`: writes the player and item information to the Console at the start
- `IDescribable`: interface for things that can describe themselves
