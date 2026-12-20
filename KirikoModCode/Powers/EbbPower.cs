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

public sealed class EbbPower : KirikoModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.PlayIndex != 0 || cardPlay.Card is not KirikoModCard { SpiritCost: > 0 } card ||
            card.Owner.Creature != Owner) return;
        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Move, cardPlay, false);
    }
}
