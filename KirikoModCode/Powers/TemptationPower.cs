using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KirikoMod.KirikoModCode.Powers;

public sealed class TemptationPower : KirikoModPower
{
    private readonly Dictionary<Creature, decimal> _preventedDamageByTarget = [];
    private bool _isResolvingTemptedAttack;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task BeforeAttack(AttackCommand attack)
    {
        _preventedDamageByTarget.Clear();
        _isResolvingTemptedAttack = attack.Attacker == Owner;

        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        MegaCrit.Sts2.Core.Entities.Cards.CardPlay? cardPlay)
    {
        if (!_isResolvingTemptedAttack || dealer != Owner || target?.IsPlayer != true)
        {
            return 1m;
        }

        // `amount` is the damage value currently being resolved for this hit,
        // so this also supports calculated and multi-hit attacks. Record it
        // before nullifying the hit, then convert the accumulated amount after
        // the complete attack resolves.
        decimal preventedDamage = Math.Max(amount, 0m);
        _preventedDamageByTarget[target] =
            _preventedDamageByTarget.GetValueOrDefault(target) + preventedDamage;
        return 0m;
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand attack)
    {
        if (attack.Attacker != Owner || !_isResolvingTemptedAttack)
        {
            return;
        }

        foreach ((Creature target, decimal preventedDamage) in _preventedDamageByTarget)
        {
            decimal healing = Math.Ceiling(preventedDamage * 0.3m);
            if (healing > 0m)
            {
                await CreatureCmd.Heal(target, healing);
            }
        }

        _preventedDamageByTarget.Clear();
        _isResolvingTemptedAttack = false;
        Flash();
        await PowerCmd.Decrement(this);
    }
}
