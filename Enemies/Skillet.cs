using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XLabDiablo.HealthSystem;

namespace XLabDiablo.Enemies
{
    public class Skillet : Monster
    {
        public Skillet(int hp, string name) : base(name)
        {
            HealthComponent = new BasicHealth(hp);
        }
    }
}
