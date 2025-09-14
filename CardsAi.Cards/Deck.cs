using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardsAi.Cards
{
    public class Deck
    {
        private List<Card> _cards;
        private static readonly Random _random = new();

        public int Count => _cards.Count;

        public Deck(int amountOfDecksInOneDeck = 1)
        {
            Reset(amountOfDecksInOneDeck);
        }

        public void Reset(int amountOfDecksInOneDeck)
        {
            _cards = new List<Card>();
            for (int i = 0; i < amountOfDecksInOneDeck; i++)
            {
                foreach (Suit suit in Enum.GetValues(typeof(Suit)))
                {
                    foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                    {
                        _cards.Add(new Card(suit, rank));
                    }
                }
            }
        }

        public void Shuffle()
        {
            int n = _cards.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
            }
        }

        public Card? Draw()
        {
            if (_cards.Count == 0) return null;
            var card = _cards[^1];
            _cards.RemoveAt(_cards.Count - 1);
            return card;
        }
    }
}
