using KirikoMod.KirikoModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Powers;

public abstract class KirikoModPower : ModPowerTemplate
{
    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = $"{GetType().ToAssetStem()}.png".PowerImagePath(),
        BigIconPath = $"{GetType().ToAssetStem()}.png".BigPowerImagePath()
    };

    public abstract override PowerType Type { get; }
    public abstract override PowerStackType StackType { get; }
}
