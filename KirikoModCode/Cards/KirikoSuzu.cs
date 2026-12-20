using KirikoMod.KirikoModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace KirikoMod.KirikoModCode.Cards;

public sealed class KirikoSuzu() : KirikoModCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar("Health", 4m),
        new PowerVar<IntangiblePower>(1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Creature[] allies = CombatState!.PlayerCreatures.Where(c => c.IsAlive).ToArray();
        foreach (Creature ally in allies)
        {
            foreach (PowerModel debuff in ally.Powers.Where(p => p.TypeForCurrentAmount == PowerType.Debuff).ToArray())
            {
                await PowerCmd.Remove(debuff);
            }

            await CreatureCmd.Heal(ally, DynamicVars["Health"].BaseValue);
            await PowerCmd.Apply<IntangiblePower>(choiceContext, ally, DynamicVars["IntangiblePower"].BaseValue, Owner.Creature, this, false);
        }

        int teamEnergy = Owner.Creature.GetPowerAmount<FoxtortPower>();
        if (teamEnergy > 0)
        {
            foreach (Creature ally in allies)
            {
                await PlayerCmd.GainEnergy(teamEnergy, ally.Player!);
            }
        }
    }

    protected override void OnUpgrade() => DynamicVars["Health"].UpgradeValueBy(3m);
}
