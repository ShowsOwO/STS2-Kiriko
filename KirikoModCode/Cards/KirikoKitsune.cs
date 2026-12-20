using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoKitsune() : KirikoModCard(0, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
{
    public override int SpiritCost => 14;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("RandomCards", 3m),
        new IntVar("CostReduction", 1m)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (var player in CombatState!.Players)
        {
            // The design selects from the complete current hand. Zero-cost and
            // X-cost cards therefore remain valid random results, even though
            // their displayed cost cannot be reduced below zero.
            List<CardModel> eligibleCards = PileType.Hand.GetPile(player).Cards.ToList();

            int cardsToReduce = IsUpgraded
                ? eligibleCards.Count
                : Math.Min((int)DynamicVars["RandomCards"].BaseValue, eligibleCards.Count);

            for (int index = 0; index < cardsToReduce; index++)
            {
                int selectedIndex = Owner.RunState.Rng.CombatCardSelection.NextInt(eligibleCards.Count);
                CardModel selected = eligibleCards[selectedIndex];
                eligibleCards.RemoveAt(selectedIndex);
                if (!selected.EnergyCost.CostsX)
                {
                    selected.EnergyCost.AddThisTurn(-(int)DynamicVars["CostReduction"].BaseValue, true);
                }
            }
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
