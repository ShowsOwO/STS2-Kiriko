using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace KirikoMod.KirikoModCode.Potions;

public sealed class SpiritTea : KirikoModPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {
        await Kitsune.GainSpiritualPower(Owner, 8, this);
        await CardPileCmd.Draw(context, 1, Owner);
    }
}
