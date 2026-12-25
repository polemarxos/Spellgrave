# Spellgrave

A PC horde-survival game. Survive fifteen minutes of the night, then face the boss. Eight heroes, each with six skills, three fusions, five talents and 63 pieces of gear of his own, three maps, mini-bosses with relics, map events, permanent upgrades, five difficulties, the endless Abyss below them, 24 achievements, a daily run that is the same for everyone, and an optional account that keeps your progress on our server.

**Heroes:** Mage, Knight, Rogue, Warlock, Barbarian, Ranger, and the Necromancer (unlocked by beating the Grave Caller).

**Controls:** WASD or arrows to move, Space to dash, 1 2 3 to pick an upgrade, Esc to pause. Gamepad: left stick, A to dash and confirm, Start to pause.

## Development
- Unity 6000.0.84f1, built-in render pipeline. The scene, materials and settings are made by `Assets/Spellgrave/Editor/BuildScript.cs`.
- `Scripts/Data.cs`, `Rig.cs` and `Sim.cs` hold the rules and use no Unity types. `Tools/Balance` runs bot games for every hero: `dotnet run -c Release -- 30`.
- `Tools/UnityCheck` compiles the scripts without Unity: `dotnet build`.
- Pushing to `dev` builds a Linux version that plays itself and uploads screenshots. "Build Windows" makes the Windows zip; it publishes a release only when started by hand with the release box ticked.

## Credits
- Heroes, skeletons and graveyard: KayKit packs by Kay Lousberg (CC0). Wraith and demon: Quaternius (CC0).
- Sounds and music: Freesound, all CC0, listed in `Assets/Spellgrave/Resources/Audio/CREDITS.txt`.
- Fonts: Grenze Gotisch and Alegreya Sans (SIL Open Font License).
