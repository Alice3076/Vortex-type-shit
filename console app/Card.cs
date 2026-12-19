using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vortex
{
    public class Card
    {
        private bool _isSpecial;
        private NormalCardType _normalType;
        private SpecialCardType _specialType;
        private int _maxHp;
        public int _currentHp { get; private set; }
        public uint _shield { get; private set; }
        public List<Ability> _abilities { get; private set; }
        private string _name;

        public Card(bool type, int maxHp, int currentHp, int shield, NormalCardType normalType, List<Ability> abilities, string name)
        {
            _maxHp = maxHp;
            _currentHp = currentHp;
            _abilities = abilities;
            _name = name;
            _normalType = normalType;
            _isSpecial = false;
        }
        public Card(bool type, int maxHp, int currentHp, int shield, SpecialCardType specialType, List<Ability> abilities, string name)
        {
            _maxHp = maxHp;
            _currentHp = currentHp;
            _abilities = abilities;
            _name = name;
            _specialType = specialType;
            _isSpecial = true;
        }

    }
}
