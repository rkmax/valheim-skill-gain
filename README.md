# SkillGain

Level up your skills faster, or slower. You set a multiplier for each skill.

## How it works

- `1` is normal, `2` is double XP, `0` stops that skill. The max is `100`.
- Every skill starts at 1 (normal XP).
- It also counts the XP your skeletons and Spirit Caller animals give you.
- It stacks with the server's skill gain world modifier and with food or potion effects.
- It doesn't change what you lose when you die.
- One gain gives at most one level. With a big multiplier you get about one level per hit, until a level needs more XP than one hit gives.

You can edit the file while you play: the next gain uses the new value, and a message lists the skills that are not at `1`.

## Install

Only you need it, nothing on the server. Needs [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `SkillGain-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/SkillGain.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

Settings: `BepInEx/config/rkmax.SkillGain.cfg`, section `[Skills]`, one line per skill (`Swords`, `Bows`, `BloodMagic`, `Run`, `Sneak`, ...).

## Build

```sh
dotnet build src/SkillGain -c Release -p:Deploy=true   # close the game first
```

Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Inspired by [SkillGainModifier](https://thunderstore.io/c/valheim/p/JuJuz1/SkillGainModifier/) by JuJuz1, which does the same thing. The code is new; none of it comes from that mod.

## License

[MIT](LICENSE)
