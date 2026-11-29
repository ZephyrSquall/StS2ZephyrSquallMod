using MegaCrit.Sts2.Core.Models;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Runs after a card gains Honed. Combat-only hook.
/// </summary>
/// <param name="card">The card that gained Honed.</param>
/// <param name="amount">The amount of Honed that was added.</param>
/// <param name="source">The abstract model that caused the card to gain Honed.</param>
public interface IAfterAddedHoned
{
    Task AfterAddedHoned(CardModel card, int amount, AbstractModel source);
}