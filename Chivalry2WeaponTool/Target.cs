using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chivalry2WeaponTool
{
    public abstract class Target
    {
        public string Name { get; }
        public int Health { get; }

        public double CutMultiplier { get; }
        public double ChopMultiplier { get; }
        public double BluntMultiplier { get; }

        protected Target(string name,int health,double cutMultiplier,double chopMultiplier,double bluntMultiplier)
        {
            Name = name;
            Health = health;
            CutMultiplier = cutMultiplier;
            ChopMultiplier = chopMultiplier;
            BluntMultiplier = bluntMultiplier;
        }
    }
}
