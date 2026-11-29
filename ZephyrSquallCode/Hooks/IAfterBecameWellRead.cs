using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Combat;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Runs when a player's Hand has enough cards for them to be Well Read. The timing of this matches the AfterHandEmptied
/// hook to ensure we don't interrupt a sequence of events, see
/// <see cref="M:CombatManager.CheckForEmptyHand(System.Nullable{CombatId},PlayerChoiceContext,Player)" /> for more
/// details. Combat-only hook.
/// </summary>
/// <param name="choiceContext">The context that is signalled in the event of a player choice.</param>
/// <param name="player">Player who got enough cards in their Hand to be Well Read.</param>
public interface IAfterBecameWellRead
{
    Task AfterBecameWellRead(PlayerChoiceContext choiceContext, Player player);
}