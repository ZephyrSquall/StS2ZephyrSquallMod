using MegaCrit.Sts2.Core.Models;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Runs after Recording a set of cards into a Book. Combat-only hook.
/// </summary>
/// <param name="cards">The cards that were Recorded.</param>
/// <param name="source">The abstract model that caused the cards to be Recorded.</param>
public interface IAfterRecorded
{
    Task AfterRecorded(IEnumerable<CardModel> cards, AbstractModel source);
}