using MegaCrit.Sts2.Core.Entities.Powers;

namespace KirikoMod.KirikoModCode.Powers;

public sealed class UrgentCarePower : KirikoModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
