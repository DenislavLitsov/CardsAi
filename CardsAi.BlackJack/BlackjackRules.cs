using CardsAi.Cards;
using System.Collections.Generic;

namespace CardsAi.BlackJack
{
    public static class BlackjackRules
    {
        // Calculate the value of a hand
        public static int CalculateHandValue(IEnumerable<Card> hand)
        {
            int value = 0;
            int aceCount = 0;
            foreach (var card in hand)
            {
                switch (card.Rank)
                {
                    case Rank.Ace:
                        aceCount++;
                        value += 11;
                        break;
                    case Rank.King:
                    case Rank.Queen:
                    case Rank.Jack:
                        value += 10;
                        break;
                    default:
                        value += (int)card.Rank;
                        break;
                }
            }
            // Adjust for aces if value > 21
            while (value > 21 && aceCount > 0)
            {
                value -= 10;
                aceCount--;
            }
            return value;
        }

        // Check if hand is blackjack (Ace + 10-value card)
        public static bool IsBlackjack(IEnumerable<Card> hand)
        {
            var cards = new List<Card>(hand);
            if (cards.Count != 2) return false;
            bool hasAce = cards.Exists(c => c.Rank == Rank.Ace);
            bool hasTenValue = cards.Exists(c => c.Rank == Rank.Ten || c.Rank == Rank.Jack || c.Rank == Rank.Queen || c.Rank == Rank.King);
            return hasAce && hasTenValue;
        }

        // Check if hand is bust (value > 21)
        public static bool IsBust(IEnumerable<Card> hand)
        {
            return CalculateHandValue(hand) > 21;
        }

        // Determine winner: returns 1 if player wins, -1 if dealer wins, 0 for tie
        public static int CompareHands(IEnumerable<Card> playerHand, IEnumerable<Card> dealerHand)
        {
            int playerValue = CalculateHandValue(playerHand);
            int dealerValue = CalculateHandValue(dealerHand);
            if (playerValue > 21) return -1;
            if (dealerValue > 21) return 1;
            if (playerValue > dealerValue) return 1;
            if (playerValue < dealerValue) return -1;
            return 0;
        }
    }
}
