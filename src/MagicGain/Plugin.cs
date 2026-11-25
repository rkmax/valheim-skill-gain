using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MagicGain;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.MagicGain";
    public const string Name = "MagicGain";
    public const string Version = "1.0.0";

    internal static ManualLogSource Log;
    internal static ConfigEntry<float> BloodMagic;
    internal static ConfigEntry<float> ElementalMagic;

    private Harmony _harmony;
    private DateTime _configWrite;
    private float _nextPoll;

    private void Awake()
    {
        Log = Logger;
        var range = new AcceptableValueRange<float>(0f, 100f);
        BloodMagic = Config.Bind("General", "BloodMagic", 2f,
            new ConfigDescription("Blood Magic experience multiplier. 1 is vanilla.", range));
        ElementalMagic = Config.Bind("General", "ElementalMagic", 2f,
            new ConfigDescription("Elemental Magic experience multiplier. 1 is vanilla.", range));
        Config.SaveOnConfigSet = false;
        _configWrite = WriteTime();
        _harmony = new Harmony(Guid);
        _harmony.PatchAll();
        Log.LogInfo($"Blood Magic x{BloodMagic.Value}, Elemental Magic x{ElementalMagic.Value}");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    private DateTime WriteTime()
    {
        string path = Config.ConfigFilePath;
        return File.Exists(path) ? File.GetLastWriteTimeUtc(path) : default;
    }

    // Reload the file when it is edited while the game runs, so the next skill gain uses it.
    private void Update()
    {
        if (Time.unscaledTime < _nextPoll)
            return;
        _nextPoll = Time.unscaledTime + 0.5f;

        DateTime write = WriteTime();
        if (write == _configWrite)
            return;
        _configWrite = write;
        Config.Reload();

        string text = $"Magia: sangre x{BloodMagic.Value:0.##}, elemental x{ElementalMagic.Value:0.##}";
        Log.LogInfo(text);
        if (Player.m_localPlayer != null && MessageHud.instance != null)
            MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, text);
    }
}

// Skills.RaiseSkill is the single path for both the player's own casts (Player.RaiseSkill) and
// the experience a summon gives its master (Character.RaiseSkill on a tamed creature with
// Tameable.m_levelUpOwnerSkill), so scaling its factor covers both.
[HarmonyPatch(typeof(Skills), nameof(Skills.RaiseSkill))]
internal static class RaiseSkillPatch
{
    private static void Prefix(Skills.SkillType skillType, ref float factor, Player ___m_player)
    {
        if (___m_player == null || ___m_player != Player.m_localPlayer)
            return;
        if (skillType == Skills.SkillType.BloodMagic)
            factor *= Plugin.BloodMagic.Value;
        else if (skillType == Skills.SkillType.ElementalMagic)
            factor *= Plugin.ElementalMagic.Value;
    }
}
