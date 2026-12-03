# Accert one — Unity 6 URP Racing Lobby & 3D Garage

Original Formula works-team headquarters lobby and modular menu architecture built in **Unity 6 (`6000.6.2f1`)** with **Universal Render Pipeline (URP)**, the **New Input System (`1.20.0`)**, and **TextMeshPro (`2.6.0`)**.

## Key Scenes
- `Assets/_AccertOne/Scenes/Bootstrap.unity` — Startup splash & async lobby loader (`GameBootstrap`)
- `Assets/_AccertOne/Scenes/MainLobby.unity` — 3D Formula team garage + 12-screen UI navigation system

## Empty Bay 01 Vehicle Presentation Architecture
`CarPresentationAnchor` (`0, 0, 0`) in `MainLobby.unity` is configured as an empty hydraulic presentation bay (`HasMountedVehicle == false`, `defaultVehiclePrefab == null`) ready for a future Formula chassis prefab drop-in via `CarPresentationController` (`MountVehicle`, `ApplyPaint`, and `IVehiclePhysicsSetup`).

## Modular Structure (`Assets/_AccertOne/`)
- `Art/` — Blender-authored modular garage FBXs, 24 URP Lit materials, PBR textures, telemetry displays, mode/circuit key art, UI sprites, icons, avatars, and TextMeshPro SDF fonts (`THIRD_PARTY_LICENSES.md`)
- `Audio/` — Ambient garage loop and synthesized UI cues (`AudioManager`)
- `Scenes/` — `Bootstrap.unity`, `MainLobby.unity`, and baked `Garage_ReflectionProbe.exr`
- `Scripts/` — Modular runtime & editor C# architecture:
  - `Core/`, `SaveSystem/`, `Audio/`, `Settings/`, `Profile/`
  - `Garage/`, `Lobby/`, `Navigation/`, `PlayModes/`
  - `Multiplayer/` (`IMultiplayerService` + offline `LocalSimulatedMultiplayerService`)
  - `Career/`, `Events/`, `SpecialDeals/`, `UI/`, `Editor/`
- `Settings/` — URP volume profile (`LobbyVolumeProfile.asset`)

## Opening in Unity
1. Clone the repository and open the folder in **Unity Hub** using **Unity 6 (`6000.6.2f1`)**.
2. Unity will rebuild `Library/` caches cleanly on first open.
3. Open `Assets/_AccertOne/Scenes/Bootstrap.unity` or `Assets/_AccertOne/Scenes/MainLobby.unity` and press **Play**.
