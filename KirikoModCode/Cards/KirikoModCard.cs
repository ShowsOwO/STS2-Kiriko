using KirikoMod.KirikoModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Cards;

public abstract class KirikoModCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    ModCardTemplate(cost, type, rarity, target)
{
    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = $"{GetType().ToAssetStem()}.png".CardImagePath(),
        BetaPortraitPath = $"beta/{GetType().ToAssetStem()}.png".CardImagePath()
    };
}
