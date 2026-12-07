using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SkillGain;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.SkillGain";
    public const string Name = "SkillGain";
    public const string Version = "1.0.0";

    private const string Section = "Skills";

    internal static ManualLogSource Log;
    internal static readonly Dictionary<Skills.SkillType, ConfigEntry<float>> Multipliers =
        new Dictionary<Skills.SkillType, ConfigEntry<float>>();

    private Harmony _harmony;
    private DateTime _configWrite;
    private float _nextPoll;

    private void Awake()
    {
        Log = Logger;
        var range = new AcceptableValueRange<float>(0f, 100f);
        foreach (Skills.SkillType skill in Enum.GetValues(typeof(Skills.SkillType)))
        {
            if (skill == Skills.SkillType.None || skill == Skills.SkillType.All)
                continue;
            float initial = skill == Skills.SkillType.BloodMagic || skill == Skills.SkillType.ElementalMagic ? 2f : 1f;
            Multipliers[skill] = Config.Bind(Section, skill.ToString(), initial,
                new ConfigDescription($"{skill} experience multiplier. 1 is vanilla, 0 stops it.", range));
        }
        Config.SaveOnConfigSet = false;
        Config.Save();
        _configWrite = WriteTime();
        _harmony = new Harmony(Guid);
        _harmony.PatchAll();
        Log.LogInfo(Summary(false));
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    // The log keeps the enum names; the on-screen message uses the game's skill names and language.
    private static string Summary(bool localized)
    {
        string changed = string.Join(", ", Multipliers
            .Where(kv => kv.Value.Value != 1f)
            .Select(kv => $"{(localized ? SkillName(kv.Key) : kv.Key.ToString())} x{kv.Value.Value:0.##}"));
        if (!localized)
            return changed.Length == 0 ? "Skills: all vanilla" : "Skills: " + changed;
        return changed.Length == 0
            ? Text.T("Skills: all vanilla", "Habilidades: todas normales")
            : Text.T("Skills: ", "Habilidades: ") + changed;
    }

    private static string SkillName(Skills.SkillType skill) =>
        Localization.instance.Localize("$skill_" + skill.ToString().ToLower());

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

        Log.LogInfo(Summary(false));
        if (Player.m_localPlayer != null && MessageHud.instance != null)
            MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, Summary(true));
    }
}

// Skills.RaiseSkill is the single path for both the player's own actions (Player.RaiseSkill) and
// the experience a summon gives its master (Character.RaiseSkill on a tamed creature with
// Tameable.m_levelUpOwnerSkill), so scaling its factor covers both.
[HarmonyPatch(typeof(Skills), nameof(Skills.RaiseSkill))]
internal static class RaiseSkillPatch
{
    private static void Prefix(Skills.SkillType skillType, ref float factor, Player ___m_player)
    {
        if (___m_player == null || ___m_player != Player.m_localPlayer)
            return;
        if (Plugin.Multipliers.TryGetValue(skillType, out ConfigEntry<float> entry))
            factor *= entry.Value;
    }
}
