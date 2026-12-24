using System;
using System.Collections.Generic;
using Zerostrap.Models;

namespace Zerostrap.Utility;

/// <summary>
/// Detecta PCs modestas (por ejemplo, Celeron N4000 con 4 GB de RAM) y aplica un perfil ligero.
/// Todo son ajustes normales de Zerostrap, de Roblox y de la lista oficial de FastFlags; no toca el proceso de Roblox.
/// </summary>
internal static class LowEndProfile
{
    private static readonly Dictionary<string, string> Flags = new(StringComparer.Ordinal)
    {
        ["DFFlagTextureQualityOverrideEnabled"] = "True",
        ["DFIntTextureQualityOverride"] = "0",
        ["FIntDebugForceMSAASamples"] = "1",
    };

    public static int LogicalCores => Environment.ProcessorCount;

    public static double TotalMemoryGb => GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024d / 1024d / 1024d;

    public static bool IsLowEnd => LogicalCores <= 2 || TotalMemoryGb <= 4.5;

    public static string PromptText() =>
        string.Format(Tr.T("I detected a modest PC ({0} cores and {1:0.0} GB of RAM). Turn on the low-end PC profile?\n\nIt sets:\n•  Roblox graphics quality to the minimum and a 30 FPS limit\n•  Low textures and no edge smoothing\n•  Turns off extras: Discord, activity tracking, overlays and join notices\n•  Zerostrap's window without transparency effects\n\nYour mods and your other FastFlags are not touched. You can change anything later in Settings."), LogicalCores, TotalMemoryGb);

    public static string ConfirmText() =>
        Tr.T("Turn on the low-end PC profile?\n\nIt sets:\n•  Roblox graphics quality to the minimum and a 30 FPS limit\n•  Low textures and no edge smoothing\n•  Turns off extras: Discord, activity tracking, overlays and join notices\n•  Zerostrap's window without transparency effects\n\nYour mods and your other FastFlags are not touched. You can change anything later in Settings.");

    public static string DoneText() =>
        Tr.T("Low-end PC profile is on. Open Roblox from Zerostrap so the new graphics settings get applied. If you still lag, also try the option to launch Roblox without Zerostrap (Settings > Game) to free more memory.");

    public static void Apply()
    {
        foreach (KeyValuePair<string, string> flag in Flags)
        {
            if (RobloxFastFlagAllowlist.IsAllowed(flag.Key))
                App.FastFlags.SetValue(flag.Key, flag.Value);
        }
        App.FastFlags.Save();

        bool gameSettingsChanged = App.GlobalSettings.SetInt("SavedQualityLevel", 1);
        gameSettingsChanged |= App.GlobalSettings.SetInt("FramerateCap", 30);
        if (gameSettingsChanged)
            App.GlobalSettings.Save();

        var settings = App.Settings.Prop;
        settings.UseDiscordRichPresence = false;
        settings.EnableActivityTracking = false;
        settings.ShowServerDetails = false;
        settings.ServerDetailsInOverlay = false;
        settings.FrameGenOverlayShow = false;
        settings.Crosshair = false;
        settings.KeystrokesOverlayEnabled = false;
        settings.MusicIslandOverlay = false;
        settings.OverlayBrowserKeepRunning = false;
        settings.NotifyGameJoins = false;
        settings.RobloxEfficiencyMode = false;
        settings.ReduceMemoryOutOfFocus = true;
        settings.WindowBackdrop = BackdropType.None;
        App.Settings.Save();
        bool verified = App.GlobalSettings.GetInt("SavedQualityLevel", -1) == 1 && App.GlobalSettings.GetInt("FramerateCap", -1) == 30;
        App.Logger.WriteLine("LowEndProfile::Apply", "Low-end PC profile applied; Roblox settings " + (verified ? "verified" : "NOT verified (open Roblox once and apply again)"));
    }
}
