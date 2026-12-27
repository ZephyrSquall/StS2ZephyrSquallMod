using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ZephyrSquall.ZephyrSquallCode.Powers;

public sealed class MullOverPower : ZephyrSquallPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override object InitInternalData() => new Data();

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature == Owner && GetInternalData<Data>().playedCards.Count < Amount)
            GetInternalData<Data>().playedCards.Add(cardPlay.Card);
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // We cannot remove the card from playedCards yet. The Draw command has the potential to auto-play a card, and
        // if it does, we rely on this power still counting the original card in BeforeCardPlayed to properly determine
        // if the auto-played card should still trigger a card draw.
        if (GetInternalData<Data>().playedCards.Contains(cardPlay.Card) && Owner.Player != null)
        {
            Flash();
            await CardPileCmd.Draw(choiceContext, Owner.Player);
            
            GetInternalData<Data>().playedCards.Remove(cardPlay.Card);
            // We could have decremented this power before drawing to avoid the need to keep the original card in
            // playedCards. But this would cause visual inconsistency with cards that directly auto-play other cards
            // (such as Uproar), which would still auto-play before decrementing this power.
            await PowerCmd.Decrement(this);
        }
    }

    private class Data
    {
        public readonly HashSet<CardModel> playedCards = new();
    }
}