using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoCinnamorollHug() : KirikoModCard(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust, CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<TemptationPower>(1m),
        new IntVar("HealingPercent", 30m)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Creature[] enemies = CombatState!.Creatures
            .Where(creature => creature.IsEnemy && creature.IsAlive)
            .ToArray();

        return PowerCmd.Apply<TemptationPower>(
            choiceContext,
            enemies,
            DynamicVars["TemptationPower"].BaseValue,
            Owner.Creature,
            this,
            false);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
