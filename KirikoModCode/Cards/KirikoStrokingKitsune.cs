using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoStrokingKitsune() : KirikoModCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [ModCardVars.Summon("SpiritualPower", 5m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int amount = (int)DynamicVars["SpiritualPower"].BaseValue;
        await Kitsune.GainSpiritualPower(Owner, amount, this);
    }

    protected override void OnUpgrade() =>
        DynamicVars["SpiritualPower"].UpgradeValueBy(2m);
}
