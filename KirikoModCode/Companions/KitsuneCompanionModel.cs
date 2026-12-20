using KirikoMod.KirikoModCode.Visuals;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Companions;

/// <summary>
/// The fox has independent animation. Its health bar mirrors Spirit.
/// </summary>
public sealed class KitsuneCompanionModel : ModMonsterTemplate
{
    public override int MinInitialHp => 1;
    public override int MaxInitialHp => 1;
    public override bool ShouldShowInCompendium => false;
    public override string CustomVisualsPath => ShrineActors.Art + "fox_idle.tres";
    protected override NCreatureVisuals TryCreateCreatureVisuals() => ShrineActors.Create(fox: true);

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
        CardModel? card
#if !STS_114
        , DamagePreviewTiming timing
#endif
        ) =>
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
