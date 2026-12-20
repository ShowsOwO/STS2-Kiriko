using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoSpiritualBlade() : KirikoModCard(1, CardType.Power, CardRarity.Common, TargetType.Self)
{
    public override int SpiritCost => 4;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<SpiritualBladePower>(4m)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<SpiritualBladePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SpiritualBladePower"].BaseValue,
            Owner.Creature,
            this,
            false);

    protected override void OnUpgrade() => DynamicVars["SpiritualBladePower"].UpgradeValueBy(4m);
}
