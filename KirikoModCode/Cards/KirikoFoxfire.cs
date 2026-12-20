using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoFoxfire() : KirikoModCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
{
    public override int SpiritCost => 5;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FoxfirePower>(1m)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<FoxfirePower>(choiceContext, cardPlay.Target ?? Owner.Creature, DynamicVars["FoxfirePower"].BaseValue, Owner.Creature, this, false);

    protected override void OnUpgrade() => DynamicVars["FoxfirePower"].UpgradeValueBy(1m);
}
