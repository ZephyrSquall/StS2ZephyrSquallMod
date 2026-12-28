using MegaCrit.Sts2.Core.Models;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Modify the amount of Honed gained by a card.
/// </summary>
/// <param name="card">Card whose Honed gain we're modifying.</param>
/// <param name="honed">The current amount of Honed this card is gaining.</param>
/// <returns>The new amount of Honed this card should gain.</returns>
public interface IModifyHoned
{
    int ModifyHoned(CardModel card, int honed);
}