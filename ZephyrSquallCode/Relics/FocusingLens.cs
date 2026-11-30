using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using ZephyrSquall.ZephyrSquallCode.Powers;

namespace ZephyrSquall.ZephyrSquallCode.Relics;

public class FocusingLens : ZephyrSquallRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<MaxHandSizeReductionPower>(3), new CardsVar(1)
    ];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom)
        {
            await PowerCmd.Apply<MaxHandSizeReductionPower>(new ThrowingPlayerChoiceContext(), Owner.Creature,
                DynamicVars.Power<MaxHandSizeReductionPower>().BaseValue, Owner.Creature, null);
        }
    }

    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        if (Owner.PlayerCombatState == null) throw new InvalidOperationException("Owner.PlayerCombatState is null");
        return player == Owner && Owner.PlayerCombatState.TurnNumber == 1 ? count + DynamicVars.Cards.BaseValue : count;
    }
}