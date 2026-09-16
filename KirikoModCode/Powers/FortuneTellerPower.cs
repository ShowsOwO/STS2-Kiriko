using KirikoMod.KirikoModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KirikoMod.KirikoModCode.Powers;

public sealed class FortuneTellerPower : KirikoModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (dealer != Owner || cardSource is not KirikoKunai || result.TotalDamage <= 0 || !target.IsEnemy)
        {
            return;
        }

        Creature? lowestHealthAlly = CombatState.PlayerCreatures
            .Where(c => c.IsAlive)
            .OrderBy(c => c.CurrentHp)
            .ThenBy(c => c.MaxHp)
            .FirstOrDefault();

        if (lowestHealthAlly != null)
        {
            Flash();
            await CreatureCmd.Heal(lowestHealthAlly, Amount);
        }
    }
}
