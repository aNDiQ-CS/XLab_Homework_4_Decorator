using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLabDiablo.HealthSystem
{
    public interface IHealthComponent
    {
        int Hp { get; }
        int MaxHp { get; }
        void TakeDamage(int damage);
        string Describe(); 
    }
}
