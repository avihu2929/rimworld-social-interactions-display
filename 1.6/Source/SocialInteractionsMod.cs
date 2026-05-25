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
    private float _overlayX = 20f;
    private float _overlayY = 20f;
    private float _overlayW = 400f;
    private float _overlayH = 250f;

    public Rect OverlayRect
    {
        get => new Rect(_overlayX, _overlayY, _overlayW, _overlayH);
        set
        {
            _overlayX = value.x;
            _overlayY = value.y;
            _overlayW = value.width;
            _overlayH = value.height;
        }
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref OverlayEnabled, "overlayEnabled", true);
        Scribe_Values.Look(ref _overlayX, "overlayX", 20f);
        Scribe_Values.Look(ref _overlayY, "overlayY", 20f);
        Scribe_Values.Look(ref _overlayW, "overlayW", 400f);
        Scribe_Values.Look(ref _overlayH, "overlayH", 250f);
    }
}
