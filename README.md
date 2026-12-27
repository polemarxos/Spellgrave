# Spellgrave

A horde-survival game for Windows and Android. Survive fifteen minutes of the night, then face the boss. Break the three seals in the Abyss to reach the First Mage and the ending. Twelve heroes, each with six skills (and two paths for every skill), three fusions, five talents and 112 pieces of gear of his own, five maps, champions, mini-bosses with relics, map events, permanent upgrades, hero mastery, five difficulties, the endless Abyss below them, 30 achievements, a daily run that is the same for everyone, and an optional account that keeps your progress on our server.

**Heroes:** Mage, Knight, Rogue, Warlock, Barbarian, Ranger, Paladin, and the Necromancer (unlocked by beating the Grave Caller).

**Controls:** WASD or arrows to move, Space to dash, 1 2 3 to pick an upgrade, Esc to pause. Gamepad: left stick, A to dash and confirm, Start to pause. On a phone: the left thumb moves, a tap on the right side dashes.

## Development
- Unity 6000.0.84f1, built-in render pipeline. The scene, materials and settings are made by `Assets/Spellgrave/Editor/BuildScript.cs`.
- `Scripts/Data.cs`, `Rig.cs` and `Sim.cs` hold the rules and use no Unity types. `Tools/Balance` runs bot games for every hero: `dotnet run -c Release -- 30`.
- `Tools/UnityCheck` compiles the scripts without Unity: `dotnet build`.
- Pushing to `dev` builds a Linux version that plays itself and uploads screenshots. "Build Android" makes a test APK. "Build Windows" makes the Windows zip; started by hand with the release box ticked, it also builds the APK and puts both in one release.

## Credits
- Heroes, skeletons and graveyard: KayKit packs by Kay Lousberg (CC0). Wraith and demon: Quaternius (CC0).
- Sounds and music: Freesound, all CC0, listed in `Assets/Spellgrave/Resources/Audio/CREDITS.txt`.
- Voices: invented with VoxCPM2 (Apache 2.0) from the texts in `Tools/Voices`; no real person was copied.
- Fonts: Grenze Gotisch and Alegreya Sans (SIL Open Font License).
