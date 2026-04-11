using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.Shrike;
using Nanoray.Shrike.Harmony;

namespace Carter.Features;

public class EnhancedDetectionManager
{
    public EnhancedDetectionManager()
    {
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Combat), nameof(Combat.TryPlayCard)),
            transpiler: new HarmonyMethod(GetType(), nameof(Combat_TryPlayCard_Transpiler))
        );
    }

    public static IEnumerable<CodeInstruction> Combat_TryPlayCard_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
    {
        try
        {
            return new SequenceBlockMatcher<CodeInstruction>(instructions)
                .Find(
                    ILMatches.Ldarg(1).ExtractLabels(out var origLabels).CreateLabel(il, out var label),
                    ILMatches.AnyLdloc,
                    ILMatches.Ldfld("deck"),
                    ILMatches.Newobj(AccessTools.DeclaredConstructor(typeof(Deck?), [typeof(Deck)])),
                    ILMatches.Call("CharacterIsMissing")
                )
                .Insert(
                    SequenceMatcherPastBoundsDirection.Before,
                    SequenceMatcherInsertionResultingBounds.JustInsertion,
                    [
                        new CodeInstruction(OpCodes.Ldarg_0).WithLabels(origLabels),
                        new CodeInstruction(OpCodes.Ldarg_1),
                        new CodeInstruction(OpCodes.Ldarg_2),
                        new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(typeof(EnhancedDetectionManager), nameof(ProcessCard))),
                        new CodeInstruction(OpCodes.Brfalse, label),
                        new CodeInstruction(OpCodes.Ldc_I4_1),
                        new CodeInstruction(OpCodes.Ret)
                    ]
                )
                .AllElements();
        }
        catch (Exception e)
        {
            ModEntry.Instance.Logger.LogError("EnhancedDetectionManager's Combat_TryPlayCard_Transpiler failed");
            ModEntry.Instance.Logger.LogError(e.ToString());
            throw;
        }
    }

    public static bool ProcessCard(Combat combat, State state, Card card)
    {
        ModEntry.Instance.Logger.LogInformation("Processing card: " + card.Name());
        // return true if the card should not be processed further because it is being sent into Enhanced's limbo
        return false;
    }
}