using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chivalry2WeaponTool
{
    public class WeaponAnalyzer
    {
        private AttackStats GetAttack(Weapon weapon, string attackName)
        {
            switch (attackName)
            {
                case "Slash":
                    return weapon.Attacks.Slash;
                case "Overhead":
                    return weapon.Attacks.Overhead;
                case "Stab":
                    return weapon.Attacks.Stab;
                default:
                    throw new ArgumentException("Неизвестный тип атаки");
            }
        }
        public double GetRange(Weapon weapon, ComparisonCategory category)
        {
            AttackStats attack = GetAttack(weapon, category.Attack);
            if (category.Name == "Alt Range")
                return attack.AltRange;
            if (category.Name == "Range")
                return attack.Range;
            throw new ArgumentException("Неизвестная категория дальности");
        }

        public double GetDamage(Weapon weapon, Target target,
                                ComparisonCategory category)
        {
            double damage;
            if (category.Attack == "Average")
            {
                AttackStats slash = weapon.Attacks.Slash;
                AttackStats overhead = weapon.Attacks.Overhead;
                AttackStats stab = weapon.Attacks.Stab;

                damage = (slash.LightDamage + slash.HeavyDamage + overhead.LightDamage + overhead.HeavyDamage + stab.LightDamage + stab.HeavyDamage) / 6.0;
            }
            else
            {
                AttackStats attack = GetAttack(weapon, category.Attack);
                switch (category.Strength)
                {
                    case "Light":
                        damage = attack.LightDamage;
                        break;
                    case "Heavy":
                        damage = attack.HeavyDamage;
                        break;
                    case "Average":
                        damage = (attack.LightDamage + attack.HeavyDamage) / 2.0;
                        break;
                    default:
                        throw new ArgumentException("Неизвестная сила атаки");
                }
            }
            double multiplier;
            switch (weapon.DamageType)
            {
                case "Cut":
                    multiplier = target.CutMultiplier;
                    break;
                case "Chop":
                    multiplier = target.ChopMultiplier;
                    break;
                case "Blunt":
                    multiplier = target.BluntMultiplier;
                    break;
                default:
                    throw new ArgumentException("Неизвестный тип урона");
            }
            return Math.Floor(damage * multiplier);
        }
        public int GetHitsToKill(Weapon weapon, Target target, ComparisonCategory category)
        {
            double damage = GetDamage(weapon, target, category);
            if (damage <= 0)
                throw new ArgumentException("Урон должен быть больше нуля");
            return (int)Math.Ceiling(target.Health / damage);
        }
        public double GetValue(Weapon weapon, Target target, ComparisonCategory category)
        {
            switch (category.Name)
            {
                case "Damage":
                    return GetDamage(weapon, target, category);
                case "Hits to Kill":
                    return GetHitsToKill(weapon, target, category);
                case "Range":
                case "Alt Range":
                    return GetRange(weapon, category);
                default:
                    throw new System.ArgumentException("Неизвестная категория");
            }
        }
    }
}