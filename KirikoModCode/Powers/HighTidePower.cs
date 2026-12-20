using KirikoMod.KirikoModCode.Companions;
using KirikoMod.KirikoModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KirikoMod.KirikoModCode.Powers;

public sealed class HighTidePower : KirikoModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        dealer == Owner && cardSource?.Type == CardType.Attack && props.IsPoweredAttack()
            && Kitsune.GetSpiritualPower(Owner.Player!) >= 10 ? Amount : 0m;
}
