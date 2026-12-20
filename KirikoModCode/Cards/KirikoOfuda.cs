using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoOfuda() : KirikoModCard(1, CardType.Skill, CardRarity.Basic, TargetType.AnyPlayer)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar("Health", 4m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // AnyPlayer does not populate CardPlay.Target when there is only one player.
        // In that case the only legal target is the owner.
        var target = cardPlay.Target ?? Owner.Creature;
        decimal multiplier = 1m + 0.2m * Owner.Creature.GetPowerAmount<UrgentCarePower>();
        decimal healing = Math.Ceiling(DynamicVars["Health"].BaseValue * multiplier);
        await Companions.Kitsune.GainSpiritualPower(Owner, 3, this);
        await CreatureCmd.Heal(target, healing);
    }

    protected override void OnUpgrade() => DynamicVars["Health"].UpgradeValueBy(2m);
}
