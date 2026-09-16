using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Rooms;
using KirikoMod.KirikoModCode.Companions;

namespace KirikoMod.KirikoModCode.Relics;

public sealed class KitsuneMask : KirikoModRelic
{
    private CardType? _lastType;
    private int _sameTypeCount;
    private bool _primed;
    private CardModel? _replayedCardToIgnore;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool ShowCounter => true;
    public override int DisplayAmount => _sameTypeCount;

    public override async Task BeforeCombatStart()
    {
        // Spiritual Power is a per-combat resource. This first point summons the
        // battlefield Kitsune display without making it a damageable creature.
        await Kitsune.GainSpiritualPower(Owner, 1, this);
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner)
        {
            ResetCounter();
        }
        return Task.CompletedTask;
    }

    public override IEnumerable<CardModel> ModifyMerchantCardPool(Player player, IEnumerable<CardModel> options)
    {
        CardModel[] original = options.ToArray();
        if (player != Owner || original.Any(card => card.Pool != player.Character.CardPool))
        {
            return original;
        }

        // The smoke-test pool has no non-Basic Attack or Skill yet. Merchant generation
        // requires both types, so provide neutral fallbacks until the full pool is implemented.
        List<CardModel> result = original.ToList();
        if (!original.Any(card => card.Type == CardType.Attack && card.Rarity != CardRarity.Basic))
        {
            result.Add(ModelDb.Card<FlashOfSteel>());
        }
        if (!original.Any(card => card.Type == CardType.Skill && card.Rarity != CardRarity.Basic))
        {
            result.Add(ModelDb.Card<Finesse>());
        }
        return result;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner != Owner || !_primed || _lastType == card.Type)
        {
            return playCount;
        }
        return playCount + 1;
    }

    public override Task AfterModifyingCardPlayCount(CardModel card)
    {
        // Triggering the relic ends the current sequence. Ignore every play iteration
        // of the replayed card so it cannot immediately seed the next sequence.
        ResetCounter();
        _replayedCardToIgnore = card;
        Flash();
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (ReferenceEquals(cardPlay.Card, _replayedCardToIgnore))
        {
            if (cardPlay.PlayIndex == cardPlay.PlayCount - 1)
            {
                _replayedCardToIgnore = null;
            }
            return Task.CompletedTask;
        }

        if (cardPlay.Card.Owner != Owner || cardPlay.PlayIndex != cardPlay.PlayCount - 1)
        {
            return Task.CompletedTask;
        }

        if (_lastType == cardPlay.Card.Type)
        {
            if (_sameTypeCount >= 2)
            {
                _sameTypeCount = 1;
                _primed = false;
                Status = RelicStatus.Normal;
            }
            else
            {
                _sameTypeCount++;
                if (_sameTypeCount == 2)
                {
                    _primed = true;
                    Status = RelicStatus.Active;
                }
            }
        }
        else
        {
            _lastType = cardPlay.Card.Type;
            _sameTypeCount = 1;
            _primed = false;
            Status = RelicStatus.Normal;
        }

        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        ResetCounter();
        return Task.CompletedTask;
    }

    private void ResetCounter()
    {
        _lastType = null;
        _sameTypeCount = 0;
        _primed = false;
        _replayedCardToIgnore = null;
        Status = RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }
}
