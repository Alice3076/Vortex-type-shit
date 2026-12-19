using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vortex
{
    public class Player
    {
        private List<Card> _hand = new();
        public List<Card> _board { get; } = new();
        public uint _boardSize;

        public uint _money;
        public uint _nbTurnActions;
        public bool _isPlayerTurn;

        public Player(uint startingMoney = 0, uint actionsPerTurn = 0)
        {
            _hand = new List<Card>();
            _board = new List<Card>();
            _money = startingMoney;
            _nbTurnActions = actionsPerTurn;
            _isPlayerTurn = false;
            _boardSize = 3;
        }
        public void startTurn()
        {
            _nbTurnActions = 1;
            _isPlayerTurn = true;
        }
        public void endTurn()
        {
            foreach (Card card in _hand)
            {
                foreach (Ability ability in card._abilities)
                {
                    if (ability._currentCooldown > 1)
                    {
                        ability._currentCooldown--;
                    }
                }
            }
            _isPlayerTurn = false;
        }
        public void RollDestiny()
        {

        }
        public void freeAction(Ability ability)
        {
            if (ability._colored && !ability._usedFreeAction)
            {
                ability.ActiveAbility();
            }
        }
        public void turnAction(Ability ability)
        {
            if (_nbTurnActions > 0)
            {
                ability.ActiveAbility();
                _nbTurnActions--;
            }
        }

    }
}
