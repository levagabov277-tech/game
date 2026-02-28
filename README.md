# CS2-like FPS Prototype (Unity + HDRP)

Выбран стек: **Unity + HDRP**.

## Базовая структура проекта

- `Assets/Scripts/` — C# логика (core/config/ui/weapons/gamemodes)
- `Maps/` — игровые карты и связанные ассеты
- `UI/` — UI ресурсы и макеты
- `Audio/` — аудиоконтент и миксы
- `Weapons/` — ассеты оружия
- `GameModes/` — правила и данные режимов
- `Config/` — JSON/INI конфиги
- `Assets/Scenes/SCENES.md` — схема стартовой сцены, меню и игровых сцен

## Сцены и загрузка карт

Настройте сцены в Unity Build Settings (см. `Assets/Scenes/SCENES.md`):

1. `Bootstrap` (стартовая)
2. `MainMenu`
3. `Game_Dust2`
4. `Game_Mirage`

`BootstrapLoader` открывает `MainMenu`, а `MapLoadingService` загружает игровые сцены по ID карты.

## Конфиги

В `Config/` добавлены:

- `weapons.json`
- `grenades.json`
- `modes.json`
- `audio_mix.json`
- `game.ini`

## Команды запуска и сборки

> Требуется установленный Unity Editor (рекомендуется 2022.3 LTS+) и HDRP package.

### Открыть проект в Unity

```bash
unityhub --projectPath .
```

### Запуск в редакторе

Откройте сцену `Bootstrap` и нажмите **Play**.

### CLI-сборка (пример)

```bash
/opt/Unity/Editor/Unity \
  -batchmode -nographics -quit \
  -projectPath "$(pwd)" \
  -buildTarget Linux64 \
  -executeMethod BuildScript.PerformLinuxBuild
```

> `BuildScript.PerformLinuxBuild` — пользовательский build-метод, который нужно добавить в `Assets/Editor/BuildScript.cs`.
