using KirikoMod.KirikoModCode.Character;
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
    public const int UltimateThreshold = 15;

    public static string SpiritualPowerId =>
        ModSecondaryResourceRegistry.GetResourceId(MainFile.ModId, SpiritualPowerLocalId);

    public static SecondaryResourceDefinition SpiritualPower { get; private set; } = null!;

    /// <summary>
    /// Raised when the ultimate is successfully played. The combat display uses
    /// this for feedback only; Spiritual Power is deliberately not consumed.
    /// </summary>
    public static event Action<Player>? UltimateActivated;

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

        // Spiritual Power is rendered through the Kitsune pet's native health bar,
        // so no secondary-resource counter is registered in the top combat UI.
    }

    public static int GetSpiritualPower(Player player) =>
        SecondaryResourceCmd.Get(player, SpiritualPowerId);

    public static bool HasSpiritualPower(Player player, int threshold) =>
        GetSpiritualPower(player) >= threshold;

    public static async Task<int> GainSpiritualPower(Player player, int amount, AbstractModel source)
    {
        int before = GetSpiritualPower(player);
        int after = await SecondaryResourceCmd.Gain(player, SpiritualPowerId, amount, source);
        await EnsureCompanionAndSync(player, after);
        MainFile.Logger.Info($"[Kitsune] Spiritual Power {before} -> {after} (+{amount}) from {source.Id}.");
        return after;
    }

    public static async Task EnsureCompanionAndSync(Player player, int? amount = null)
    {
        Creature? companion = FindCompanion(player);
        int spiritualPower = amount ?? GetSpiritualPower(player);

        if (companion is null && spiritualPower > 0)
        {
            companion = await PlayerCmd.AddPet<KitsuneCompanionModel>(player);
            MainFile.Logger.Info("[Kitsune] Added independent Kitsune pet to combat.");
        }

        if (companion is null)
        {
            return;
        }

        // The creature HP is a display mirror only. Set commands refresh the
        // native NHealthBar without treating Spiritual Power as healing or damage.
        companion.HpDisplay = HpDisplay.Normal;
        await CreatureCmd.SetMaxHp(companion, MaxSpiritualPower);
        await CreatureCmd.SetCurrentHp(companion, Math.Clamp(spiritualPower, 0, MaxSpiritualPower));
        SyncCompanionPresentation(companion, spiritualPower);
    }

    /// <summary>
    /// Custom pets normally use the generic pet layout. That path both places a
    /// full-size monster at the player's feet and hides its entire state display
    /// when interaction is disabled. Kitsune deliberately uses Osty's visual
    /// presentation while retaining its own model and gameplay rules.
    /// </summary>
    private static void SyncCompanionPresentation(Creature companion, int spiritualPower)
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

        // Reuse the native Osty scale and player-relative offset. A minimum of
        // one keeps the summoned visual non-zero while the mirrored bar is 0/30.
        companionNode.OstyScaleToSize(Math.Max(spiritualPower, 1), 0d);

        // Keep the creature out of mouse/controller target navigation, but show
        // its native health bar as the independent Spiritual Power meter.
        companionNode.ToggleIsInteractable(false);
        NCreatureStateDisplay? stateDisplay =
            companionNode.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar");
        if (stateDisplay is not null)
        {
            stateDisplay.Visible = true;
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

    public static void ActivateUltimate(Player player)
    {
        MainFile.Logger.Info($"[Kitsune] Ultimate activated at {GetSpiritualPower(player)} Spiritual Power; resource not consumed.");
        UltimateActivated?.Invoke(player);
    }
}
