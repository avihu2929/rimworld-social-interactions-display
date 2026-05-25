using HarmonyLib;
using UnityEngine;
using Verse;

namespace SocialInteractionsDisplay;

public class SocialInteractionsMod : Mod
{
    public static SocialInteractionsSettings Settings;

    public SocialInteractionsMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<SocialInteractionsSettings>();
        new Harmony("avihu.socialinteractionsdisplay").PatchAll();
    }

    public override string SettingsCategory() => "Social Interactions Display";
}

public class SocialInteractionsSettings : ModSettings
{
    public bool OverlayEnabled = true;
    public Rect OverlayRect = new Rect(20, 20, 400, 250);

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref OverlayEnabled, "overlayEnabled", true);
        Scribe_Values.Look(ref OverlayRect, "overlayRect", new Rect(20, 20, 400, 250));
    }
}
