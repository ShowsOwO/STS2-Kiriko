using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoKyoshiArts() : KirikoModCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
{
    public override int SpiritCost => 6;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<KyoshiArtsPower>(1m)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target ?? Owner.Creature;
        return PowerCmd.Apply<KyoshiArtsPower>(
            choiceContext,
            target,
            DynamicVars["KyoshiArtsPower"].BaseValue,
            Owner.Creature,
            this,
            false);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
