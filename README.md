# SkillGain

Valheim BepInEx mod. Multiplies the experience gained in any skill, each with its own value.

Config file `BepInEx/config/rkmax.SkillGain.cfg`, section `Skills`: one key per vanilla skill (`Swords`, `Bows`, `BloodMagic`, `ElementalMagic`, `Run`, `Sneak`, ...), each a multiplier from 0 to 100. `1` is vanilla and `0` stops that skill's experience. Every skill starts at `1` except `BloodMagic` and `ElementalMagic`, which start at `2`. The file is written in full on the first launch.

Each gain fills at most one level and the rest is dropped (`Skills.Skill.Raise`), so a high value levels about once per gain until the level requirement passes it.

Covers experience from your own actions and the experience your summons (skeletons, Spirit Caller animals) give you. Stacks with the server's skill gain world modifier and with status effects that change skill gain. Does not change the skill loss on death.

The file is watched while the game runs: edit a value and the next gain uses it. A message lists the skills not at 1.

Client only, other players need nothing: skills live on each character and are raised by its own client.

Build and deploy (game closed): `dotnet build src/SkillGain -c Release -p:Deploy=true`.

## Credits

Inspired by [SkillGainModifier](https://thunderstore.io/c/valheim/p/JuJuz1/SkillGainModifier/) by JuJuz1, which takes the same approach (a prefix on `Skills.RaiseSkill`). The code is new; none of it comes from that mod.
