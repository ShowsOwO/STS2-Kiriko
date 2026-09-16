using System.Reflection;
using HarmonyLib;
using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Entities.Players;
using STS2RitsuLib.Combat.SecondaryResources;

namespace KirikoMod.KirikoModCode.Patches;

/// <summary>
/// Spiritual Power is shown by the companion's native NHealthBar. Suppress only
/// its generic RitsuLib top-bar counter so the same value is not drawn twice.
/// </summary>
[HarmonyPatch]
internal static class SpiritualPowerCombatUiPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(
            typeof(SecondaryResourceVisibility),
            "IsVisibleInCombatUi",
            [typeof(SecondaryResourceDefinition), typeof(Player), typeof(bool)]);

    private static void Postfix(SecondaryResourceDefinition definition, ref bool __result)
    {
        if (definition.Id == Kitsune.SpiritualPowerId)
        {
            __result = false;
        }
    }
}
