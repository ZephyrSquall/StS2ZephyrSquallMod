using BaseLib.Hooks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace ZephyrSquall.ZephyrSquallCode.Powers;

public sealed class MaxHandSizeReductionPower : ZephyrSquallPower, IMaxHandSizeModifier
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int ModifyMaxHandSize(Player player, int currentMaxHandSize)
    {
        if (player.Creature == Owner) return currentMaxHandSize - Amount;
        return currentMaxHandSize;
    }
}