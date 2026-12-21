using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Chivalry2WeaponTool
{
    public interface IWeaponRepository
    {
        List<Weapon> Load(string filePath);
    }
}