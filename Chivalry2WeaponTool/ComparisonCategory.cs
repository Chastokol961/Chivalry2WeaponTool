using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chivalry2WeaponTool
{
    public class ComparisonCategory
    {
        public string Name { get; set; }
        public string Attack { get; set; }
        public string Strength { get; set; }

        public string DisplayName
        {
            get
            {
                if (string.IsNullOrEmpty(Strength))
                    return $"{Name}-{Attack}";
                return $"{Name}-{Attack}-{Strength}";
            }
        }
        public ComparisonCategory(string name, string attack, string strength)
        {
            Name = name;
            Attack = attack;
            Strength = strength;
        }
    }
}