using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SocialInteractionsDisplay;

[StaticConstructorOnStartup]
[HarmonyPatch(typeof(PlaySettings), nameof(PlaySettings.DoPlaySettingsGlobalControls))]
public static class Patch_ToggleButton
{
    private static readonly Texture2D ToggleIcon;

    static Patch_ToggleButton()
    {
        ToggleIcon = ContentFinder<Texture2D>.Get("UI/Icons/Comms", false)
            ?? ContentFinder<Texture2D>.Get("UI/Icons/Chat", false)
            ?? TexButton.Info;
    }

    public static void Postfix(WidgetRow row, bool worldView)
    {
        if (worldView || row is null)
            return;

        var settings = SocialInteractionsMod.Settings;
        bool enabled = settings.OverlayEnabled;

        row.ToggleableIcon(ref enabled, ToggleIcon, "Toggle social interactions overlay",
            SoundDefOf.Mouseover_ButtonToggle);

        if (enabled != settings.OverlayEnabled)
        {
            settings.OverlayEnabled = enabled;
            settings.Write();
        }
    }
}
