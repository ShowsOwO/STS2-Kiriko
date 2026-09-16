using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoFortuneTeller() : KirikoModCard(1, CardType.Power, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FortuneTellerPower>(1m)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<FortuneTellerPower>(choiceContext, Owner.Creature, DynamicVars["FortuneTellerPower"].BaseValue, Owner.Creature, this, false);

    protected override void OnUpgrade() => DynamicVars["FortuneTellerPower"].UpgradeValueBy(1m);
}
