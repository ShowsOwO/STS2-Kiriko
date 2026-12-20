using KirikoMod.KirikoModCode.Visuals;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using STS2RitsuLib.Combat.SecondaryResources;

namespace KirikoMod.KirikoModCode.Companions;

/// <summary>
/// Logical combat companion owned by Kiriko. Spiritual Power is deliberately
/// independent from creature HP, so incoming damage can never lower it.
/// </summary>
public static class Kitsune
{
    public const string DisplayName = "Kitsune";
    public const string SpiritualPowerLocalId = "SPIRITUAL_POWER";
    public const int InitialSpiritualPower = 0;
    public const int MaxSpiritualPower = 30;
    public const int OpeningPower = 3;

    public static string SpiritualPowerId =>
        ModSecondaryResourceRegistry.GetResourceId(MainFile.ModId, SpiritualPowerLocalId);

    public static SecondaryResourceDefinition SpiritualPower { get; private set; } = null!;

    // Listen to committed changes, including costs paid by RitsuLib before OnPlay.
    private sealed class Mirror : ISecondaryResourceHookListener
    {
        public Task AfterSecondaryResourceChanged(SecondaryResourceChangeContext context) =>
            context.Definition.Id == SpiritualPowerId
                ? EnsureCompanionAndSync(context.Player, context.NewAmount, context.Delta)
                : Task.CompletedTask;
    }

    public static void Register()
    {
        ModSecondaryResourceRegistry registry = ModSecondaryResourceRegistry.For(MainFile.ModId);
        SpiritualPower = registry.Register(
            SpiritualPowerLocalId,
            new SecondaryResourceDefinition(
                defaultAmount: InitialSpiritualPower,
                baseMaxAmount: MaxSpiritualPower,
                minAmount: 0,
                hardMaxAmount: MaxSpiritualPower,
                turnStartPolicy: SecondaryResourceTurnStartPolicy.None,
                persistencePolicy: SecondaryResourcePersistencePolicy.None,
                locTable: "static_hover_tips",
                titleKey: "KIRIKO_MOD_RESOURCE_SPIRITUAL_POWER.title",
                descriptionKey: "KIRIKO_MOD_RESOURCE_SPIRITUAL_POWER.description",
                smallIconPath: $"{MainFile.ResPath}/images/kitsune/spiritual_power.svg",
                largeIconPath: $"{MainFile.ResPath}/images/kitsune/spiritual_power.svg")
            {
                ClampToMaxAmount = true
            });

        SecondaryResourceHook.RegisterGlobalListener(new Mirror());
    }

    public static int GetSpiritualPower(Player player) =>
        SecondaryResourceCmd.Get(player, SpiritualPowerId);

    public static Task<int> GainSpiritualPower(Player player, int amount, AbstractModel source) =>
        SecondaryResourceCmd.Gain(player, SpiritualPowerId, amount, source);

    private static async Task EnsureCompanionAndSync(Player player, int spiritualPower, int delta)
    {
        Creature? companion = FindCompanion(player);
        if (companion is null && spiritualPower > 0)
        {
            companion = await PlayerCmd.AddPet<KitsuneCompanionModel>(player);
            MainFile.Logger.Info("[Kitsune] Added independent Kitsune pet to combat.");
        }

        if (companion is null)
        {
            return;
        }

        // Zero real HP would trigger Kill and remove the pet from combat hooks.
        // Keep it alive at 1 and show an empty native bar via the display patch.
        companion.HpDisplay = HpDisplay.Normal;
        companion.SetMaxHpInternal(MaxSpiritualPower);
        companion.SetCurrentHpInternal(Math.Clamp(spiritualPower, 1, MaxSpiritualPower));
        SyncCompanionPresentation(companion, spiritualPower, delta);
    }

    /// <summary>
    /// Custom pets normally use the generic pet layout. That path both places a
    /// full-size monster at the player's feet and hides its entire state display
    /// when interaction is disabled. Kitsune deliberately uses Osty's visual
    /// positioning while retaining its own sprite and gameplay rules.
    /// </summary>
    private static void SyncCompanionPresentation(Creature companion, int spiritualPower, int delta)
    {
        NCombatRoom? room = NCombatRoom.Instance;
        if (room is null)
        {
            return;
        }

        NCreature? companionNode = room.GetCreatureNode(companion);
        if (companionNode is null)
        {
            return;
        }

        if (delta != 0)
        {
            ShrineActors.Play(companionNode.Visuals, delta > 0 ? "gain" : "spend");
        }

        // Reuse the native Osty scale and player-relative offset. A minimum of
        // one keeps the summoned visual non-zero while the mirrored bar is 0/30.
        companionNode.ScaleAndPositionOsty(Math.Max(spiritualPower, 1), 0d);

        // Keep the creature out of mouse/controller target navigation, but show
        // its native health bar as the independent Spiritual Power meter.
        companionNode.SetIsInteractable(false, false);
        NCreatureStateDisplay? stateDisplay =
            companionNode.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar");
        if (stateDisplay is not null)
        {
            stateDisplay.Visible = true;
            // A change between 0 and 1 does not fire a creature HP event.
            stateDisplay.GetNodeOrNull<NHealthBar>("%HealthBar")?.RefreshValues();
        }

        // Match native local-Osty draw order so the pet sits beside/behind the
        // player rather than covering the character sprite.
        NCreature? ownerNode = room.GetCreatureNode(companion.PetOwner?.Creature);
        Godot.Node? parent = companionNode.GetParent();
        if (ownerNode is not null && parent is not null)
        {
            parent.MoveChild(companionNode, ownerNode.GetIndex());
        }
    }

    public static Creature? FindCompanion(Player player) =>
        player.Creature.Pets.FirstOrDefault(creature => creature.Monster is KitsuneCompanionModel);
}
