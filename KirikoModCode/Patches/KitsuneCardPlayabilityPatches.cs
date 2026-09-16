using System.Reflection;
using HarmonyLib;
using KirikoMod.KirikoModCode.Cards;
using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace KirikoMod.KirikoModCode.Patches;

internal static class KitsuneCardPlayability
{
    internal static bool IsBelowThreshold(CardModel card) =>
        card is KirikoKitsune &&
        card.IsInCombat &&
        !Kitsune.HasSpiritualPower(card.Owner, Kitsune.UltimateThreshold);
}

[HarmonyPatch]
internal static class KitsuneCanPlaySimplePatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(typeof(CardModel), nameof(CardModel.CanPlay), Type.EmptyTypes);

    private static void Postfix(CardModel __instance, ref bool __result)
    {
        if (KitsuneCardPlayability.IsBelowThreshold(__instance))
        {
            __result = false;
        }
    }
}

[HarmonyPatch]
internal static class KitsuneCanPlayDetailedPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(
            typeof(CardModel),
            nameof(CardModel.CanPlay),
            [typeof(UnplayableReason).MakeByRefType(), typeof(AbstractModel).MakeByRefType()]);

    private static void Postfix(
        CardModel __instance,
        ref bool __result,
        ref UnplayableReason reason,
        ref AbstractModel? preventer)
    {
        if (!KitsuneCardPlayability.IsBelowThreshold(__instance))
        {
            return;
        }

        __result = false;
        reason = UnplayableReason.BlockedByCardLogic;
        preventer = __instance;
    }
}
