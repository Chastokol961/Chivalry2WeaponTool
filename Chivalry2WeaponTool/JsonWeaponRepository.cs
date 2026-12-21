using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Chivalry2WeaponTool
{
    public class JsonWeaponRepository : IWeaponRepository
    {
        public List<Weapon> Load(string filePath)
        {
            string json = File.ReadAllText(filePath);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Weapon>? weapons = JsonSerializer.Deserialize<List<Weapon>>(json, options);
            return weapons ?? new List<Weapon>();
        }
    }
}