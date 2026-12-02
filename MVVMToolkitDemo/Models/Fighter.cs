using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVMToolkitDemo.Models
{
    public class Fighter
    {
        private string _name = "";
        private int _hp = 100;
        private int _maxHP = 100;
        private int _attack = 10;
        private bool _isAlive = true;
        private bool _isDefending = false;

        public double CurrentHP => _maxHP == 0 ? 0 : (double)_maxHP / _maxHP;
    }
}
