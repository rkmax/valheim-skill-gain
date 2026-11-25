# MagicGain

Valheim BepInEx mod. Multiplies the experience gained in Blood Magic and Elemental Magic.

Config file `BepInEx/config/rkmax.MagicGain.cfg`, section `General`:

| Key | Default | Meaning |
|---|---|---|
| `BloodMagic` | `2` | Blood Magic experience multiplier, 0 to 100; 1 is vanilla |
| `ElementalMagic` | `2` | Elemental Magic experience multiplier, 0 to 100; 1 is vanilla |

Covers experience from your own casts and the experience your summons (skeletons, Spirit Caller animals) give you. Stacks with the server's skill gain world modifier and with status effects that change skill gain.

The file is watched while the game runs: edit a value and the next gain uses it. A message shows the new values.

Client only, other players need nothing: skills live on each character and are raised by its own client.

Build and deploy (game closed): `dotnet build src/MagicGain -c Release -p:Deploy=true`.
