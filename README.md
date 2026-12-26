# Counter Heart 2 (CH2)

Original mobile-first FPS prototype for Unity 2022.3.62f1.

## Prototype features
- First-person movement, jump, gravity and mouse/touch look.
- Mobile movement joystick, swipe aiming, fire, jump and reload controls.
- First-person rifle viewmodel assembled from primitive meshes.
- Hitscan firing, 30-round magazine, reserve ammo and reload timing.
- Main menu, CT/T team selection, pause screen, crosshair, ammo HUD and scoreboard.
- ASHFORD Victorian-style street blockout with two bombsites, CT/T spawns, street props, gas lamps, and a lightweight tactical radar.
- Static environment flags for Unity batching, plus a greybox training arena with team spawn markers and damageable targets.

## Generate the maps
1. Open the project in Unity 2022.3.62f1 and wait for compilation.
2. Select **Tools → CH2 → Build ASHFORD Map** to generate the standalone Victorian-style ASHFORD street map.
3. The generated scene is saved as `Assets/CH2/Scenes/CH2_Ashford.unity`; open it and press Play.
4. The older greybox test arena remains available through **Tools → CH2 → Create Prototype Scene**.

ASHFORD currently uses built-in Unity geometry and materials, so it does not require the separate Victorian Street asset archive. It is a first playable blockout, not a finished photorealistic map; imported detailed assets, lighting polish, collision review, and gameplay testing are still pending.\n\n### Optional Victorian Street model upgrade\n1. Download the free `VictorianStreet_Free_glTF.zip` (48 MB) from [cerberies3D on itch.io](https://cerberies3d.itch.io/victorian-street-free). The pack contains 21 modular Victorian models and PBR materials.\n2. Open the project in Unity 2022.3.62f1 and let Package Manager install `com.unity.cloud.gltfast` (declared in `Packages/manifest.json`). Extract the archive so the `.gltf`, matching `.bin`, and `textures/` folder stay together, then copy the complete `VictorianStreet_Free_glTF` folder into `Assets/CH2/Imported/VictorianStreet`. Unity glTFast imports `.gltf` files as native assets/prefabs. (The pack's FBX alternative is 213 MB.)\n3. Open `CH2_Ashford.unity`, then run **Tools → CH2 → Upgrade ASHFORD With Imported Models**. The editor tool matches the pack's `VI_081_Gas_Street_Lamp`, `VI_085_Hand_Cart`, `VI_083_Street_Bench`, `VI_025_Ale_Cask`, and `VI_044_Crate_Nailed` models by name, then replaces the corresponding temporary street props. It adds mesh colliders to imported static props and is designed to be safely re-run without stacking duplicate imported props.\n4. Inspect the result: model naming varies by package, and scale, pivots, colliders, materials and lighting must be checked in Unity. The upgrade tool does not rebuild the map or guarantee a final playable result.
5. To inspect the architectural modules before replacing the blockout buildings, run **Tools → CH2 → Preview ASHFORD Architecture Assets**. It places window-wall, door-wall, brick-wall and cobblestone samples outside the playable street at X=45. This is an inspection layout only; it does not alter the live facades or road.
6. Run **Tools → CH2 → Audit ASHFORD Imported Assets**. The tool writes `Assets/CH2/Reports/ASHFORD_Asset_Audit.txt` with imported mesh dimensions, vertex counts, materials, shaders and texture references. It does not modify the scene; use the report to validate model scale and import quality before architecture integration.
7. Run **Tools → CH2 → Build ASHFORD Orientation Matrix** to place 16 rotation samples each for a wall and cobblestone model outside the playable map at X=60. Compare the front face, vertical axis and measured dimensions in Scene view/Console before choosing a production orientation. This diagnostic does not replace the live facades or road.

Desktop: WASD, hold right mouse button and move to aim, left mouse to fire, Space to jump, R to reload, Tab for scoreboard.
Mobile: left side to move, swipe right side to aim, FIRE / JUMP / RELOAD buttons.

This repository contains prototype source code, not a verified APK. Android builds require a configured Unity Android toolchain and a valid Unity license.
