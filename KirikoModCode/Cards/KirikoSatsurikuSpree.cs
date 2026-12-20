using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoSatsurikuSpree() : KirikoModCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SatsurikuSpreePower>(1m)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<SatsurikuSpreePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SatsurikuSpreePower"].BaseValue,
            Owner.Creature,
            this,
            false);

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
