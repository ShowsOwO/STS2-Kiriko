using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Models.Capabilities;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoKitsune() : KirikoModCard(1, CardType.Skill, CardRarity.Rare, TargetType.AllAllies),
    ICardPlayStateContributor
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("SpiritualPowerThreshold", Kitsune.UltimateThreshold)];

    bool? ICardPlayStateContributor.CanPlay(CardModel card)
    {
        if (!card.IsInCombat)
        {
            return null;
        }

        return Kitsune.HasSpiritualPower(card.Owner, Kitsune.UltimateThreshold);
    }

    bool ICardPlayStateContributor.HasTurnEndInHandEffect(CardModel card) => false;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // The sheet currently leaves the ultimate's gameplay payload open. For
        // this test unit it visibly activates the companion while preserving the
        // entire Spiritual Power total, as specified.
        Kitsune.ActivateUltimate(Owner);
        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
    }
}
