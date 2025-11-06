using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XLabDiablo.HealthSystem;

namespace XLabDiablo.Enemies
{
    public class Monster
    {
        public string Name { get; }
        public IHealthComponent HealthComponent { get; set; }

        public int Hp => HealthComponent?.Hp ?? 0;

        public Monster(string name)
        {
            Name = name;
        }

        public void TakeDamage(int damage)
        {
            HealthComponent?.TakeDamage(damage);
        }

        public override string ToString() => $"{Name}: Hp {Hp}/{HealthComponent?.MaxHp ?? 0} | {HealthComponent?.Describe()}";
    }
}
