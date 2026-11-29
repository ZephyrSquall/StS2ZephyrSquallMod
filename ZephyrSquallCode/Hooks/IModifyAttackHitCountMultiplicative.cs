using MegaCrit.Sts2.Core.Commands.Builders;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

/// <summary>
/// Multiply the number of times the specified attack will hit. This is necessary because the base game only has a
/// single method that is used for additive hit count modifiers, and we must ensure multiplicative hit count modifiers
/// from this mod act after them.
/// </summary>
/// <param name="attack">Attack whose hit count we're modifying.</param>
/// <param name="hitCount">The current number of times this attack should hit.</param>
/// <returns>The new number of times this attack should hit.</returns>
public interface IModifyAttackHitCountMultiplicative
{
    int ModifyAttackHitCountMultiplicative(AttackCommand attack, int hitCount);
}