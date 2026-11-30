using MegaCrit.Sts2.Core.Entities.Powers;

namespace ZephyrSquall.ZephyrSquallCode.Powers;

// Much like TheHuntPower, this power does nothing and the actual behaviour lives in the EyesInTheSky card.
public sealed class EyesInTheSkyPower : ZephyrSquallPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}