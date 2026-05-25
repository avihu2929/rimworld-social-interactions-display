using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SocialInteractionsDisplay;

public struct InteractionEntry
{
    public string LogText;
    public string InteractionLabel;
    public int TickCreated;
    public Pawn Initiator;
    public Pawn Recipient;
}

public static class InteractionTracker
{
    private static readonly Queue<InteractionEntry> _entries = new Queue<InteractionEntry>();
    private const int MaxEntries = 7;

    internal static readonly FieldInfo _fieldInitiator = AccessTools.Field(typeof(PlayLogEntry_Interaction), "initiator");
    internal static readonly FieldInfo _fieldRecipient = AccessTools.Field(typeof(PlayLogEntry_Interaction), "recipient");
    internal static readonly FieldInfo _fieldIntDef = AccessTools.Field(typeof(PlayLogEntry_Interaction), "intDef");

    public static IEnumerable<InteractionEntry> Entries => _entries;

    public static void AddInteraction(string text, string interactionLabel, Pawn initiator, Pawn recipient)
    {
        _entries.Enqueue(new InteractionEntry
        {
            LogText = text,
            InteractionLabel = interactionLabel,
            TickCreated = Find.TickManager?.TicksGame ?? 0,
            Initiator = initiator,
            Recipient = recipient
        });

        while (_entries.Count > MaxEntries)
            _entries.Dequeue();
    }

    public static void Clear()
    {
        _entries.Clear();
    }
}

[HarmonyPatch(typeof(PlayLog), nameof(PlayLog.Add))]
public static class Patch_PlayLogAdd
{
    public static void Postfix(LogEntry entry)
    {
        if (entry is PlayLogEntry_Interaction interaction)
        {
            var initiator = (Pawn)InteractionTracker._fieldInitiator.GetValue(interaction);
            var recipient = (Pawn)InteractionTracker._fieldRecipient.GetValue(interaction);
            var intDef = (InteractionDef)InteractionTracker._fieldIntDef.GetValue(interaction);

            if (initiator != null && initiator.Spawned && initiator.Map == Find.CurrentMap)
            {
                string text = interaction.ToGameStringFromPOV(initiator);
                if (!string.IsNullOrEmpty(text))
                {
                    string interactionLabel = intDef?.LabelCap ?? "";
                    InteractionTracker.AddInteraction(text, interactionLabel, initiator, recipient);
                }
            }
        }
    }
}
