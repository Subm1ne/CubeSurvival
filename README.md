# Cube Survival

A simple 3D Unity game. You move a cube with WASD / arrow keys. Red cubes are traps that hurt you, green cubes are potions that heal you. If your health reaches 0, the game is over.

## Roles
- **Main character** = `PlayerController` (the cube you move with the keyboard)
- **Protected value** = `Health` (never below 0, never above max health) + `IsAlive` (calculated, get only)
- **Decreases it** = `Trap` (red cube)
- **Increases it** = `HealthPotion` (green cube)
- **Data class** = `PlayerStats(name, maxHealth, speed)`, created with `new` in `PlayerController.Start()`
