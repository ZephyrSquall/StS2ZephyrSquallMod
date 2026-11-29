using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ZephyrSquall.ZephyrSquallCode.Hooks;
using ZephyrSquall.ZephyrSquallCode.Utilities;

namespace ZephyrSquall.ZephyrSquallCode.Patches;

public class WellReadTracker
{
    public static bool WasWellReadAtStartOfCardPlay;
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
internal class PlayStartPatch
{
    [HarmonyPrefix]
    private static bool TrackWellReadCardPlayStartPatch(PlayerChoiceContext choiceContext, Creature? target,
        bool isAutoPlay, ResourceInfo resources, bool skipCardPileVisuals, CardModel __instance)
    {
        WellReadTracker.WasWellReadAtStartOfCardPlay = ZephyrQueries.IsWellRead(__instance.Owner);
        return true;
    }
}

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
            await ZephyrHooks.AfterBecameWellRead(choiceContext, player);

        await originalTask;
    }
}