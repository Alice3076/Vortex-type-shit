using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vortex
{
    public class Player
    {
        public List<Card> _hand;
        public List<Card> _board;

        public uint _money;
        public uint _nbTurnActions;
        public bool _playerTurn;

        private void CallADestiny()
        {

        }
        private void freeAction(Ability ability)
        {
            if (ability.isColored() && !ability.usedFreeAction())
            {
                ability.ActiveAbility();
            }
        }
        private void turnAction(Ability ability)
        {
            ability.ActiveAbility();
        }

    }
}
