using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace vortex
{
    public class Ability
    {
        private bool _colored;
        private bool _passive;
        private string _action;
        private bool _usedFreeAction;
        private int _nbCharges;
        private string _description;
        //attack, heal, stun, buff, swap hp, conditions, destiny, create token, shield, redirect, dmg reduction, revive, copy other ability, sniper dmg, connect two cards, remove abilities, swap two cards
        public Ability(bool colored, bool passive, string action ,int nbCharges, string description)
        {
            _colored = colored;
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _nbCharges = nbCharges;
            _description = description;
        }
        public bool isColored()
        {
            return _colored;
        }
        public bool usedFreeAction()
        {
            return _usedFreeAction;
        }
        public void ActiveAbility()
        {
            //does the activated ability
        }
        public void TriggeredAbility()
        {
            //does the triggered ability
        }
    }
}
