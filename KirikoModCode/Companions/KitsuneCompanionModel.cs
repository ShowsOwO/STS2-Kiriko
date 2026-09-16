using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Companions;

/// <summary>
/// A distinct pet model that borrows Osty's current visuals without becoming
/// Osty in gameplay. Its HP is only a native health-bar mirror of Spiritual Power.
/// </summary>
public sealed class KitsuneCompanionModel : ModMonsterTemplate
{
    public override int MinInitialHp => 1;
    public override int MaxInitialHp => 1;
    public override bool IsHealthBarVisible => true;
    public override bool ShouldShowInCompendium => false;
    public override string CustomVisualsPath => "res://scenes/creature_visuals/osty.tscn";

    // Pets do not take autonomous monster turns; this inert state only satisfies
    // MonsterModel's state-machine initialization contract.
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState idle = new("KITSUNE_IDLE", _ => Task.CompletedTask, []);
        return new MonsterMoveStateMachine([idle], idle);
    }

    public override bool ShouldAllowTargeting(Creature target) =>
        target.Monster is not KitsuneCompanionModel;

    public override bool ShouldAllowHitting(Creature creature) =>
        creature.Monster is not KitsuneCompanionModel;

    public override bool ShouldDie(Creature creature) =>
        creature.Monster is not KitsuneCompanionModel;

    public override bool ShouldCreatureBeRemovedFromCombatAfterDeath(Creature creature) =>
        creature.Monster is not KitsuneCompanionModel;

    public override decimal ModifyHpLostBeforeOsty(
        Creature target,
        decimal hpLoss,
        ValueProp props,
        Creature? dealer,
        CardModel? card) =>
        target.Monster is KitsuneCompanionModel ? 0m : hpLoss;

    public override bool TryModifyPowerAmountReceived(
        PowerModel power,
        Creature target,
        decimal amount,
        Creature? applier,
        out decimal modifiedAmount)
    {
        if (target.Monster is KitsuneCompanionModel)
        {
            modifiedAmount = 0m;
            return true;
        }

        modifiedAmount = amount;
        return false;
    }
}
