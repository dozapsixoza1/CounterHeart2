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

ASHFORD currently uses built-in Unity geometry and materials, so it does not require the separate Victorian Street asset archive. It is a first playable blockout, not a finished photorealistic map; imported detailed assets, lighting polish, collision review, and gameplay testing are still pending.

Desktop: WASD, hold right mouse button and move to aim, left mouse to fire, Space to jump, R to reload, Tab for scoreboard.
Mobile: left side to move, swipe right side to aim, FIRE / JUMP / RELOAD buttons.

This repository contains prototype source code, not a verified APK. Android builds require a configured Unity Android toolchain and a valid Unity license.
