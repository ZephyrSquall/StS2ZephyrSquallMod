using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ZephyrSquall.ZephyrSquallCode.Cards;
using ZephyrSquall.ZephyrSquallCode.Utilities;

namespace ZephyrSquall.ZephyrSquallCode.Patches;

[HarmonyPatch(typeof(CombatManager), "CheckForEmptyHand", typeof(CombatTurnState), typeof(PlayerChoiceContext),
    typeof(Player))]
internal class CheckForBecameWellReadPatch
{
    [HarmonyPostfix]
    private static void CheckForEmptiedHandPostfix(ref Task __result, CombatManager __instance,
        CombatTurnState turnState, PlayerChoiceContext choiceContext, Player player)
    {
        __result = AsyncWrapper(__result, __instance, turnState, choiceContext, player);
    }

    private static async Task AsyncWrapper(Task originalTask, CombatManager combatManager, CombatTurnState turnState,
        PlayerChoiceContext choiceContext, Player player)
    {
        if (turnState.IsInProgress && !combatManager.IsExecutingCardOrPotionEffect(player) &&
            ZephyrQueries.IsWellRead(player))
        {
            if (player.PlayerCombatState == null) throw new InvalidOperationException("player.PlayerCombatState is null");
            List<InspiredStrike> inspiredStrikes = player.PlayerCombatState.AllCards.OfType<InspiredStrike>().ToList();
            foreach (InspiredStrike inspiredStrike in inspiredStrikes)
            {
                if (!inspiredStrike.HasBeenPlayedThisTurn) await CardCmd.AutoPlay(choiceContext, inspiredStrike, null);
            }
        }

        await originalTask;
    }
}