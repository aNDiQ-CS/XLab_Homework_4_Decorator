using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLabDiablo.HealthSystem
{
    public abstract class HealthDecorator : IHealthComponent
    {
        public IHealthComponent Inner { get; }
        public int Hp => Inner.Hp;
        public int MaxHp => Inner.MaxHp;

        protected HealthDecorator(IHealthComponent inner)
        {
            Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public virtual void TakeDamage(int damage)
        {
            Inner.TakeDamage(damage);
        }

        public virtual string Describe() => Inner.Describe() + " -> " + GetType().Name;
    }
}
