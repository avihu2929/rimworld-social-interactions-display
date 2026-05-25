using HarmonyLib;
using RimWorld;
using Verse;

namespace SocialInteractionsDisplay;

[HarmonyPatch(typeof(Map), nameof(Map.FinalizeInit))]
public static class Patch_OverlayDraw
{
    public static void Postfix(Map __instance)
    {
        if (__instance.GetComponent<SocialInteractionsOverlay>() == null)
        {
            __instance.components.Add(new SocialInteractionsOverlay(__instance));
        }
    }
}
