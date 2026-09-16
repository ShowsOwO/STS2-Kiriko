using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoShuffling() : KirikoModCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ShufflingPower>(2m)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<ShufflingPower>(choiceContext, Owner.Creature, DynamicVars["ShufflingPower"].BaseValue, Owner.Creature, this, false);

    protected override void OnUpgrade() => DynamicVars["ShufflingPower"].UpgradeValueBy(2m);
}
