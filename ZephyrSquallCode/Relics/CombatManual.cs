using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ZephyrSquall.ZephyrSquallCode.Hooks;
using ZephyrSquall.ZephyrSquallCode.Patches;
using ZephyrSquall.ZephyrSquallCode.Utilities;

namespace ZephyrSquall.ZephyrSquallCode.Relics;

public class CombatManual : ZephyrSquallRelic, IModifyHoned
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ZephyrHoverTips.Honed()];

    public int ModifyHoned(CardModel card, int honed)
    {
        if (card.Owner == Owner && CardModifierTracker.HonedAmount[card] == 0)
        {
            Flash();
            return honed * 2;
        }

        return honed;
    }
}