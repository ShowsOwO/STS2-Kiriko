using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace KirikoMod.KirikoModCode.Powers;

public sealed class WallClimbPower : KirikoModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldClearBlock(Creature creature) => creature != Owner;

    public override Task AfterPreventingBlockClear(AbstractModel preventer, Creature creature)
    {
        if (preventer == this && creature == Owner)
        {
            Flash();
        }

        return Task.CompletedTask;
    }
}
