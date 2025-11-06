using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLabDiablo.HealthSystem
{
    public class MissEffectHealth : HealthDecorator
    {
        private readonly int _missPercent;
        private static readonly Random _rng = new Random();
        public MissEffectHealth(int missPercent, IHealthComponent inner) : base(inner)
        {
            if (missPercent < 0 || missPercent > 100) throw new ArgumentOutOfRangeException(nameof(missPercent));
            _missPercent = missPercent;
        }

        public override void TakeDamage(int damage)
        {
            if (damage <= 0) return;
            var roll = _rng.Next(0, 100);
            if (roll < _missPercent) return;            
            base.TakeDamage(damage);
        }

        public override string Describe() => Inner.Describe() + $" -> Miss({_missPercent}%)";
    }
}
