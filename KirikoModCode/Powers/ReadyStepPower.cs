using KirikoMod.KirikoModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace KirikoMod.KirikoModCode.Powers;

public sealed class ReadyStepPower : KirikoModPower
{
    private int _pendingReplays;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner || cardPlay.Card is not KirikoSwiftStep)
        {
            return;
        }

        Flash();
        await PlayerCmd.GainEnergy(Amount, Owner.Player!);
        _pendingReplays++;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (_pendingReplays <= 0 || card.Owner.Creature != Owner || card is KirikoSwiftStep)
        {
            return playCount;
        }
        return playCount + _pendingReplays;
    }

    public override Task AfterModifyingCardPlayCount(CardModel card)
    {
        _pendingReplays = 0;
        Flash();
        return Task.CompletedTask;
    }
}
