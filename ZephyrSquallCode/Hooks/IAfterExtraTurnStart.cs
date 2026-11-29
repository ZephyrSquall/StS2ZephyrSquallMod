using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Hooks;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Runs after an extra turn begins. Unlike <see cref="M:Hook.AfterTakingExtraTurn" />, this runs once no many how many
/// players are participating in the extra turn, and runs on all models instead of just the model responsible for
/// granting the player the extra turn. Combat-only hook.
/// </summary>
/// <param name="combatState">State of the combat that the extra turn is about to start in.</param>
public interface IAfterExtraTurnStart
{
    Task AfterExtraTurnStart(ICombatState combatState);
}