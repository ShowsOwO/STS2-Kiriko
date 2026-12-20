using STS2RitsuLib.Models.Capabilities;
using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Combat.SecondaryResources;
using KirikoMod.KirikoModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Cards;

public abstract class KirikoModCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    ModCardTemplate(cost, type, rarity, target), IModelCapabilitySource
{
    public virtual int SpiritCost => 0;

    public void BuildDefaultCapabilities(ModelCapabilityList capabilities)
    {
        if (SpiritCost > 0) capabilities.Add<SpiritPayment>();
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = $"{GetType().ToAssetStem()}.png".CardImagePath(),
        BetaPortraitPath = $"{GetType().ToAssetStem()}.png".CardImagePath()
    };
}

public sealed class SpiritPayment : CardCapability, ICardSecondaryResourceUseContributor
{
    public IEnumerable<SecondaryResourcePlayUse> GetSecondaryResourceUses(CardModel card)
    {
        if (card is KirikoModCard { SpiritCost: > 0 } move)
            yield return new SecondaryResourcePlayUse("kiriko_spirit", Kitsune.SpiritualPowerId,
                new SecondaryResourceCost(move.SpiritCost), SecondaryResourceUseKind.RequiredCost);
    }
}
