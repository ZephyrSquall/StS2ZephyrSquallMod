using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Runs after a player Overflows. This runs once for each individual card that couldn't be drawn, meaning a single Draw
/// command could trigger this hook multiple times. Combat-only hook.
/// </summary>
/// <param name="choiceContext">The context that is signalled in the event of a player choice.</param>
/// <param name="player">The player who Overflowed.</param>
/// <param name="fromHandDraw">Whether the failing draw was part of the initial card draws at the start of your
/// turn.</param>
public interface IAfterOverflowed
{
    Task AfterOverflowed(PlayerChoiceContext choiceContext, Player player, bool fromHandDraw);
}