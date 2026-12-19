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
        public bool _colored { get; private set; }
        public bool _usedFreeAction { get; private set; }
        private bool _passive;
        private uint? _nbCharges = null;//if starts null doesnt have any
        private int? _cooldown = null;//if starts null doesnt have any
        public uint? _currentCooldown { get; set; }//if starts null doesnt have any
        private string _description;

        private string _action;
        public Ability(bool passive, string action, string description)
        {
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _description = description;
        }
        public Ability( bool passive, string action, uint nbCharges, string description)
        {
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _nbCharges = nbCharges;
            _description = description;
        }
        public Ability(bool colored, bool passive, string action, uint nbCharges, string description)
        {
            _colored = colored;
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _nbCharges = nbCharges;
            _description = description;
        }
        public Ability(bool passive, string action, int cooldown, string description)
        {
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _cooldown = cooldown;
            _currentCooldown = 0;
            _description = description;
        }
        public Ability(bool colored, bool passive, string action, int cooldown, string description)
        {
            _colored = colored;
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _cooldown = cooldown;
            _currentCooldown = 0;
            _description = description;
        }
        public Ability(bool passive, string action, uint nbCharges, int cooldown, string description)
        {
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _nbCharges = nbCharges;
            _cooldown = cooldown;
            _currentCooldown = 0;
            _description = description;
        }
        public Ability(bool colored, bool passive, string action, uint nbCharges, int cooldown, string description)
        {
            _colored = colored;
            _passive = passive;
            _action = action;
            _usedFreeAction = false;
            _nbCharges = nbCharges;
            _cooldown = cooldown;
            _currentCooldown = 0;
            _description = description;
        }
        public void ActiveAbility()
        {
            if (_nbCharges != null && _cooldown != null && _currentCooldown != null && _currentCooldown < 1)
            {
                //does the activated ability
            }
        }
        public void TriggeredAbility()
        {
            //does the triggered ability
        }
    }
}
