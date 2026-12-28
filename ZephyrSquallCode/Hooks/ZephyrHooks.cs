using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ZephyrSquall.ZephyrSquallCode.Hooks;

public class ZephyrHooks
{
    public static async Task AfterAddedHoned(CardModel card, int amount, AbstractModel source)
    {
        if (card.CombatState == null) throw new InvalidOperationException("card.CombatState is null");
        foreach (var model in card.CombatState.IterateHookListeners().OfType<IAfterAddedHoned>())
            await model.AfterAddedHoned(card, amount, source);
    }
    
    public static async Task AfterBecameWellRead(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature.CombatState == null) throw new InvalidOperationException("player.Creature.CombatState is null");
        foreach (var model in player.Creature.CombatState.IterateHookListeners().OfType<IAfterBecameWellRead>())
            await model.AfterBecameWellRead(choiceContext, player);
    }
    
    public static async Task AfterOverflowed(PlayerChoiceContext choiceContext, Player player, bool fromHandDraw)
    {
        if (player.Creature.CombatState == null) throw new InvalidOperationException("player.Creature.CombatState is null");
        foreach (var model in player.Creature.CombatState.IterateHookListeners().OfType<IAfterOverflowed>())
            await model.AfterOverflowed(choiceContext, player, fromHandDraw);
    }

    public static async Task AfterRecorded(List<CardModel> cards)
    {
        if (cards.Count > 0)
        {
            ICombatState combatState = cards[0].CombatState ?? throw new InvalidOperationException("cards[0].CombatState is null");
            foreach (var model in combatState.IterateHookListeners().OfType<IAfterRecorded>())
                await model.AfterRecorded(cards);
        }
    }
    
    public static async Task AfterExtraTurnStart(ICombatState combatState)
    {
        foreach (var model in combatState.IterateHookListeners().OfType<IAfterExtraTurnStart>())
            await model.AfterExtraTurnStart(combatState);
    }

    public static int ModifyAttackHitCountMultiplicative(ICombatState combatState, AttackCommand attackCommand,
        int originalHitCount)
    {
        int hitCount = originalHitCount;
        foreach (var model in combatState.IterateHookListeners().OfType<IModifyAttackHitCountMultiplicative>())
            hitCount = model.ModifyAttackHitCountMultiplicative(attackCommand, hitCount);
        return hitCount;
    }
    
    public static int ModifyHoned(CardModel card, int originalHoned)
    {
        if (card.CombatState == null) throw new InvalidOperationException("card.CombatState is null");
        int honed = originalHoned;
        foreach (var model in card.CombatState.IterateHookListeners().OfType<IModifyHoned>())
            honed = model.ModifyHoned(card, honed);
        return honed;
    }
}