using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoSwiftStep() : KirikoModCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    protected override IEnumerable<MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await Companions.Kitsune.GainSpiritualPower(Owner, 2, this);
        await CardPileCmd.Draw(choiceContext, 1, Owner);
        int extendedLimit = Owner.Creature.GetPowerAmount<ShufflingPower>();
        if (extendedLimit <= 0)
        {
            CardModel? selected = (await CardSelectCmd.FromHand(
                choiceContext,
                Owner,
                new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
                null,
                this)).FirstOrDefault();

            if (selected != null)
            {
                await CardCmd.Exhaust(choiceContext, selected);
            }
            return;
        }

        foreach (PileType pileType in new[] { PileType.Draw, PileType.Hand, PileType.Discard })
        {
            CardModel[] available = pileType.GetPile(Owner).Cards.ToArray();
            if (available.Length == 0)
            {
                continue;
            }

            IEnumerable<CardModel> selected = await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                available,
                Owner,
                new CardSelectorPrefs(SelectionScreenPrompt, 0, Math.Min(extendedLimit, available.Length)));

            foreach (CardModel card in selected.ToArray())
            {
                await CardCmd.Exhaust(choiceContext, card);
            }
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
