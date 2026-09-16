using KirikoMod.KirikoModCode.Extensions;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Potions;

public abstract class KirikoModPotion : ModPotionTemplate
{
    public override PotionAssetProfile AssetProfile => new()
    {
        ImagePath = $"{GetType().ToAssetStem()}.png".PotionImagePath(),
        OutlinePath = $"{GetType().ToAssetStem()}.png".PotionOutlineImagePath()
    };
}
