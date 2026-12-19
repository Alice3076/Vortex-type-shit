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
        private NormalCardType? _normalType = null;
        private SpecialCardType? _specialType = null;
        private int _maxHp;
        private int _currentHp;
        private List<Ability> _abilities;
        private string _name;

        public Card(bool type, int maxHp, int currentHp, NormalCardType normalType, List<Ability> abilities, string name)
        {
            _maxHp = maxHp;
            _currentHp = currentHp;
            _abilities = abilities;
            _name = name;
            _normalType = normalType;
            _isSpecial = false;
        }
        public Card(bool type, int maxHp, int currentHp, SpecialCardType specialType, List<Ability> abilities, string name)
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
