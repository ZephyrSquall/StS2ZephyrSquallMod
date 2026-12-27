using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ZephyrSquall.ZephyrSquallCode.Utilities;

namespace ZephyrSquall.ZephyrSquallCode.Cards;

public class ScientificMethod() : ZephyrSquallCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        IsMutable ? ZephyrHoverTips.Record(Owner) : ZephyrHoverTips.Record(),
        HoverTipFactory.FromCard<Book>(IsUpgraded)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        IEnumerable<CardModel> cards = PileType.Discard.GetPile(Owner).Cards.TakeLast(DynamicVars.Cards.IntValue);
        if (CombatState == null) throw new InvalidOperationException("CombatState is null");
        await Book.CreateInHand(Owner, cards, CombatState);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}