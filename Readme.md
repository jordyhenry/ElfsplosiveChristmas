# 🎄 Elfsplosive Christmas

> *A festive Unity prototype exploring modular systems, emergent behavior, and chaos in a gift factory full of elves.*

---

## 🧝 Overview

**Elfsplosive Christmas** is a Unity prototype where colorful elves wander across a factory, interact with one another, and — depending on their color — either multiply or explode.

This project was developed as a small sandbox to explore **system-driven gameplay**, **testable architecture**, and **modular behaviors** within Unity.

**Current features:**
- Four spawners producing unique elf types.
- Random autonomous movement.
- Collision-based behavior (multiply or explode).
- Simple UI for adjusting spawn rates in real time.

---

## ▶️ How to Run

1. Clone the repository.
2. Open it in **Unity 2022 LTS** (or newer).
3. Load the `Stage_0` Scene and press **Play**.
4. Use the UI sliders to control each spawner’s interval.

---

## 🧩 How to Create a New Level

### 1. Create a Scene
- Create a new Unity scene and add it to Build Settings.
- Build your environment and place your 3D objects.

### 2. Place Elf Spawners
- Add instances of  
  `Assets/_ElfsplodingChristmas/Prefabs/ElfSpawner.prefab`
- Configure properties:
  - **Pool Initial Size** – how many elves to pre-create.
  - **Max Capacity** – total concurrent elves.
  - **Lazy Loading** – enable runtime creation.
  - **Spawn Rate (sec)** – interval between spawns.

**IMPORTANT**: the pooling properties cannot be changed at runtime

### 3. Assign Elf Data
Each spawner references an `ElfData` asset (`BlueElfData`, `RedElfData`, etc.)  
You can find them in: `Assets/_ElfsplodingChristmas/Data/`

The `ElfData` also defines the color scheme for the factory object😉

### 4. Stage Manager
Create an empty object and add the **Stage Manager** component.  
Assign:
- `Stage Color Configuration`
- `View Collection`

Both are located in `Assets/_ElfsplodingChristmas/Data/`.

### 5. Bake Navigation
Add a `NavMeshSurface`, bake it, and adjust if needed.

---

## 🎨 Creating New Elves or Color Configurations

### Create New Color Configuration
- Right click in Project view →  
  `Create/Elfsploding Christmas/Color Configuration`
- Edit or add color entries.
- Reference it in the Stage Manager.

If you need to add new color types go to `Assets/_ElfsplodingChristmas/Scripts/Core/Domain/ColorConfiguration.cs` there is a `ColorTypeEnum` enum there.

### Create New Elf
- Right click →  
  `Create/Elfsploding Christmas/Elf Data`
- Configure:
  - Color Type
  - Awareness Radius
  - Speed
  - Collision Cooldown
- Assign the new asset to a spawner.
