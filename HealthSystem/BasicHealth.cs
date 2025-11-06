using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLabDiablo.HealthSystem
{
    public class BasicHealth : IHealthComponent
    {
        private int _hp;
        public int MaxHp { get; }

        public int Hp => _hp;

        public BasicHealth(int hp)
        {
            MaxHp = hp;
            _hp = hp;
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0) return;
            _hp -= damage;
            if (_hp < 0) _hp = 0;
        }

        public string Describe() => "BasicHealth";
    }
}
