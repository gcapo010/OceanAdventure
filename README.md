# Ocean Prototype - MVP

A minimum-playable Unity prototype for a singleplayer pirate RPG.
Engine: **Unity 6.3 LTS**, **3D URP**, low-poly PS1-style.

## 1. Folder Structure

Inside the Unity project's `Assets/` folder:

```
Assets/
  Scenes/
    Main.unity
  Scripts/
    PlayerShipController.cs
    ShipCameraFollow.cs
    PlayerCargo.cs
    DockSellZone.cs
    GameManager.cs
    SimpleHUD.cs
  Materials/
    M_Ocean.mat
    M_Ship.mat
    M_Island.mat
    M_Dock.mat
  Prefabs/        (optional, for later)
```

The `Scripts/` files are in this repo. Drop the whole `Assets/Scripts` folder into your Unity project, or copy each file to the same path.

## 2. Required Packages

- **TextMeshPro**: in Unity 6 it ships with the `com.unity.ugui` package and is auto-included. The first time you add a UI Text - TextMeshPro component, Unity will pop up "TMP Importer" - click **Import TMP Essentials**. (If for some reason it is missing: `Window > Package Manager > Unity Registry > TextMeshPro > Install`.)
- **Universal RP**: assumed present since you created a URP project.

## 3. Scene Hierarchy (Main.unity)

```
Main (Scene)
- Directional Light
- GameManager                (empty GameObject)
- Ocean                      (Plane, scale 100 x 1 x 100)
- Player                     (empty GameObject, Tag = "Player")
    - ShipBody               (Cube, visual only)
    - ShipBow                (small Cube at the front, marks forward)
- Main Camera                (with ShipCameraFollow)
- Island                     (empty GameObject)
    - IslandMesh             (Cylinder, scaled flat)
    - Dock                   (Cube, sticking out from island)
    - DockSellZone           (Cube collider, set as trigger)
- Canvas                     (UI - Canvas, Screen Space Overlay)
    - CargoLabel             (TextMeshPro - Text, top-left)
    - GoldLabel              (TextMeshPro - Text, top-left, below cargo)
- EventSystem                (auto-created with Canvas)
```

## 4. Step-by-Step Setup

### 4.1 Create the scene
1. `File > New Scene > Basic (URP)`. Save as `Assets/Scenes/Main.unity`.

### 4.2 Ocean
1. `GameObject > 3D Object > Plane`. Rename to **Ocean**.
2. Position `(0, 0, 0)`, Scale `(100, 1, 100)`.
3. Create `Assets/Materials/M_Ocean.mat` (URP/Lit). Set Base Color to a deep blue. Drag onto Ocean.

### 4.3 GameManager
1. `GameObject > Create Empty`. Rename to **GameManager**.
2. Add Component -> `GameManager` script.
3. Set `Starting Gold = 0`.

### 4.4 Player ship
1. `GameObject > Create Empty`. Rename **Player**. Position `(0, 0.5, 0)`.
2. Set its **Tag** to `Player` (Inspector top -> Tag dropdown -> Add Tag if needed, then assign).
3. Add Component -> `Rigidbody`. Mass `50`. Use Gravity ON. (Constraints are set by the script.)
4. Add Component -> `Box Collider` directly on Player, size approx `(2, 1, 4)`. (Or put it on ShipBody and parent under Player; either works.)
5. Add Component -> `PlayerShipController` script.
6. Add Component -> `PlayerCargo` script. Starting Cargo `10`, Max Cargo `50`.
7. Children for visuals:
   - **ShipBody**: `3D Object > Cube` parented to Player. Scale `(1.5, 0.6, 3.5)`. Material `M_Ship` (brown).
   - **ShipBow**: another small Cube, parented to Player, position `(0, 0.4, 1.6)`, scale `(0.4, 0.4, 1.0)`. This makes it obvious which way is forward.
   - Make sure these child cubes have their own colliders **removed** (we use the parent's collider).

### 4.5 Camera
1. Select **Main Camera**.
2. Add Component -> `ShipCameraFollow` script.
3. Drag the **Player** GameObject into the `Target` field.
4. Default offset `(0, 5, -10)` works.

### 4.6 Island and Dock
1. `GameObject > Create Empty`. Rename **Island**. Position `(30, 0, 0)`.
2. Child **IslandMesh**: `3D Object > Cylinder`, Scale `(8, 0.5, 8)`. Y position `0.25`. Material `M_Island` (sandy color).
3. Child **Dock**: `3D Object > Cube`, position `(-7, 0.4, 0)` relative to island, Scale `(4, 0.4, 1.5)`. Material `M_Dock` (wood brown).
4. Child **DockSellZone**: `3D Object > Cube`. Position it just off the dock, e.g. `(-9, 0.5, 0)` relative to island. Scale `(3, 2, 3)`.
   - Disable the **Mesh Renderer** (so it is invisible) but keep the **Box Collider**.
   - On the Box Collider, tick **Is Trigger**.
   - Add Component -> `DockSellZone` script. `Gold Per Cargo = 10`. `Player Tag = "Player"`.

### 4.7 UI (TextMeshPro)
1. `GameObject > UI > Canvas`. (If TMP Essentials are not yet imported, the first TMP Text you add will prompt you - click **Import TMP Essentials**.)
2. Inside Canvas: `UI > Text - TextMeshPro`. Rename **CargoLabel**. Anchor to top-left. Set its RectTransform position to e.g. `(20, -20)` with anchor preset top-left. Text "Cargo: 0 / 0".
3. Duplicate to make **GoldLabel** below it. Text "Gold: 0".
4. Create empty child of Canvas called **HUD**. Add Component -> `SimpleHUD` script.
5. In the HUD inspector, drag:
   - **Cargo** -> the Player GameObject (it has the PlayerCargo component).
   - **Cargo Label** -> CargoLabel.
   - **Gold Label** -> GoldLabel.

### 4.8 Lighting / Sky (optional polish)
- Set the Directional Light rotation to something like `(50, -30, 0)`.
- Camera Background can be a flat sky-blue color (Solid Color) to keep the PS1 vibe.

## 5. Inspector Tuning Reference

PlayerShipController:
- Acceleration Force: 800
- Reverse Force: 400
- Max Speed: 12
- Linear Drag: 1.2
- Turn Torque: 200
- Angular Drag: 3
- Min Speed For Full Turn: 1.5

ShipCameraFollow:
- Offset: (0, 5, -10)
- Position Lerp: 5
- Rotation Lerp: 4
- Look At Height: 1.0

PlayerCargo:
- Starting Cargo: 10
- Max Cargo: 50

DockSellZone:
- Gold Per Cargo: 10
- Player Tag: Player

GameManager:
- Starting Gold: 0

## 6. Test Checklist

- [ ] Press **Play**. The HUD shows `Cargo: 10 / 50` and `Gold: 0`.
- [ ] **W** / Up arrow: ship accelerates forward.
- [ ] **S** / Down arrow: ship reverses.
- [ ] **A** / **D**: ship turns. Turning is weak when stopped, normal when moving.
- [ ] Ship reaches a top speed and stops accelerating beyond it.
- [ ] Releasing keys: ship slows down due to drag.
- [ ] Camera stays behind the ship and rotates smoothly with it.
- [ ] Sail to the island. Drive into the dock trigger zone.
- [ ] Console logs `Sold 10 cargo for 100 gold.`.
- [ ] HUD updates to `Cargo: 0 / 50` and `Gold: 100`.
- [ ] Re-entering the trigger with 0 cargo does nothing.
- [ ] Ship stays upright (constraints freeze pitch/roll and Y position).
- [ ] No NullReference errors in the Console.

## 7. Out of Scope (for this milestone)

No multiplayer, no quests, no crew, no combat, no procgen, no ship interiors, no buoyancy/wave physics. The ocean is a flat plane.
