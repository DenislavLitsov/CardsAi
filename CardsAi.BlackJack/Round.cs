using CardsAi.Cards;
using System;
using System.Collections.Generic;

namespace CardsAi.BlackJack
{
    public class Round
    {
        private Deck _deck;
        private List<List<Card>> _playerHands;
        private List<int> _playerBets;
        private List<Card> _dealerHand;
        private int _baseBet;
        private bool _isPlayerTurn;

        public Round(int baseBet = 10, int amountOfDecks = 1)
        {
            _deck = new Deck(amountOfDecks);
            _deck.Shuffle();
            _baseBet = baseBet;
            _playerHands = new List<List<Card>> { new List<Card>() };
            _playerBets = new List<int> { baseBet };
            _dealerHand = new List<Card>();
            _isPlayerTurn = true;
            DealInitialCards();
        }

        private void DealInitialCards()
        {
            for (int i = 0; i < 2; i++)
            {
                _playerHands[0].Add(_deck.Draw()!);
                _dealerHand.Add(_deck.Draw()!);
            }
        }

        public IReadOnlyList<List<Card>> PlayerHands => _playerHands;
        public IReadOnlyList<int> PlayerBets => _playerBets;
        public IReadOnlyList<Card> DealerHand => _dealerHand;
        public bool IsPlayerTurn => _isPlayerTurn;

        public bool CanSplit(int handIndex = 0)
        {
            var hand = _playerHands[handIndex];
            return hand.Count == 2 && hand[0].Rank == hand[1].Rank;
        }

        public bool Split(int handIndex = 0)
        {
            if (!CanSplit(handIndex)) return false;
            var hand = _playerHands[handIndex];
            var newHand = new List<Card> { hand[1], _deck.Draw()! };
            hand.RemoveAt(1);
            hand.Add(_deck.Draw()!);
            _playerHands.Add(newHand);
            _playerBets.Add(_baseBet);
            return true;
        }

        public void RaiseBet(int handIndex, int amount)
        {
            _playerBets[handIndex] += amount;
        }

        public bool Hit(int handIndex = 0)
        {
            if (!_isPlayerTurn) return false;
            _playerHands[handIndex].Add(_deck.Draw()!);
            if (BlackjackRules.IsBust(_playerHands[handIndex]))
            {
                // End turn for this hand if bust
                return false;
            }
            return true;
        }

        public void Stand()
        {
            _isPlayerTurn = false;
            DealerPlay();
        }

        private void DealerPlay()
        {
            while (BlackjackRules.CalculateHandValue(_dealerHand) < 17)
            {
                _dealerHand.Add(_deck.Draw()!);
            }
        }

        public List<int> GetResults()
        {
            var results = new List<int>();
            foreach (var hand in _playerHands)
            {
                results.Add(BlackjackRules.CompareHands(hand, _dealerHand));
            }
            return results;
        }
    }
}
