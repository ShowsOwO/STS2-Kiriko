using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KirikoMod.KirikoModCode.Relics;

public sealed class PaperCrane : KirikoModRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterCardExhausted(PlayerChoiceContext context, CardModel card, bool causedByEthereal)
    {
        if (card.Owner != Owner) return;
        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, 2m, ValueProp.Move, null, false);
    }
}
