using KirikoMod.KirikoModCode.Extensions;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Relics;

public abstract class KirikoModRelic : ModRelicTemplate
{
    public override RelicAssetProfile AssetProfile => new()
    {
        IconPath = $"{GetType().ToAssetStem()}.png".RelicImagePath(),
        IconOutlinePath = $"{GetType().ToAssetStem()}_outline.png".RelicImagePath(),
        BigIconPath = $"{GetType().ToAssetStem()}.png".BigRelicImagePath()
    };
}
