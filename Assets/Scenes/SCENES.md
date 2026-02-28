# Scene setup (Unity + HDRP)

Add these scenes to **Build Settings** in this order:

1. `Bootstrap` (index 0) — contains `BootstrapLoader` and transitions to MainMenu.
2. `MainMenu` — menu UI with `MainMenuController`.
3. `Game_Dust2` — gameplay scene for Dust2-like map.
4. `Game_Mirage` — gameplay scene for Mirage-like map.

`MapLoadingService` resolves map IDs to scene names.
