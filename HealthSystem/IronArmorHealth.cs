using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLabDiablo.HealthSystem
{
    public class IronArmorHealth : HealthDecorator, IArmor
    {
        private readonly int _flatReduction;

        public IronArmorHealth(IHealthComponent inner, int flatReduction = 15) : base(inner)
        {
            if (HealthDecoratorUtil.HasArmor(inner))
                throw new InvalidOperationException("Cannot add IronArmor: armor already exists.");
            _flatReduction = flatReduction;
        }

        public override void TakeDamage(int damage)
        {
            if (damage <= 0) return;
            var reduced = damage - _flatReduction;
            if (reduced < 0) reduced = 0;
            base.TakeDamage(reduced);
        }

        public override string Describe() => Inner.Describe() + $" -> IronArmor(-{_flatReduction})";
    }
}
