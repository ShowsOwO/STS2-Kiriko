using Godot;
using HarmonyLib;
using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace KirikoMod.KirikoModCode.Patches;

// Spending and playability now belong to RitsuLib's required-cost pipeline.
[HarmonyPatch(typeof(NHealthBar), nameof(NHealthBar.RefreshValues))]
internal static class EmptySpiritBarPatch
{
    private static void Postfix(Creature ____creature, MegaLabel ____hpLabel,
        Control ____hpForeground, Control ____hpMiddleground)
    {
        if (____creature?.Monster is not KitsuneCompanionModel ||
            ____creature.PetOwner is not { } owner || owner.PlayerCombatState is null ||
            Kitsune.GetSpiritualPower(owner) != 0) return;

        ____hpForeground.Visible = false;
        ____hpMiddleground.Visible = false;
        ____hpLabel.SetTextAutoSize($"0/{Kitsune.MaxSpiritualPower}");
    }
}
