using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vortex
{
    public class Card
    {
        public bool _isSpecial;
        public NormalCardType _normalType;
        public SpecialCardType _specialType;
        public int _maxHp;
        public int _currentHp;
        public uint _shield;
        public List<Ability> _abilities;
        public string _name;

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
