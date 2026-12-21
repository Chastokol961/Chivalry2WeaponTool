using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chivalry2WeaponTool
{
    public class CategoryList
    {
        private List<ComparisonCategory> categories;

        public CategoryList()
        {
            categories = new List<ComparisonCategory>();

            categories.Add(new ComparisonCategory("Damage", "Slash", "Light"));
            categories.Add(new ComparisonCategory("Damage", "Slash", "Heavy"));
            categories.Add(new ComparisonCategory("Damage", "Overhead", "Light"));
            categories.Add(new ComparisonCategory("Damage", "Overhead", "Heavy"));
            categories.Add(new ComparisonCategory("Damage", "Stab", "Light"));
            categories.Add(new ComparisonCategory("Damage", "Stab", "Heavy"));
    
            categories.Add(new ComparisonCategory("Damage", "Slash", "Average"));
            categories.Add(new ComparisonCategory("Damage", "Overhead", "Average"));
            categories.Add(new ComparisonCategory("Damage", "Stab", "Average"));
            categories.Add(new ComparisonCategory("Damage", "Average", ""));

            categories.Add(new ComparisonCategory("Hits to Kill", "Slash", "Light"));
            categories.Add(new ComparisonCategory("Hits to Kill", "Slash", "Heavy"));
            categories.Add(new ComparisonCategory("Hits to Kill", "Overhead", "Light"));
            categories.Add(new ComparisonCategory("Hits to Kill", "Overhead", "Heavy"));
            categories.Add(new ComparisonCategory("Hits to Kill", "Stab", "Light"));
            categories.Add(new ComparisonCategory("Hits to Kill", "Stab", "Heavy"));

            categories.Add(new ComparisonCategory("Range", "Slash", ""));
            categories.Add(new ComparisonCategory("Range", "Overhead", ""));
            categories.Add(new ComparisonCategory("Range", "Stab", ""));

            categories.Add(new ComparisonCategory("Alt Range", "Slash", ""));
            categories.Add(new ComparisonCategory("Alt Range", "Overhead", ""));
            categories.Add(new ComparisonCategory("Alt Range", "Stab", ""));
        }

        public List<ComparisonCategory> GetCategories()
        {
            return categories;
        }
    }
}