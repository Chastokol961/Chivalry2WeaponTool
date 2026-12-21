using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chivalry2WeaponTool
{
    public class Weapon
    {
        public string Name { get; set; }
        public string DamageType { get; set; }
        public WeaponAttacks Attacks { get; set; }
    }
}