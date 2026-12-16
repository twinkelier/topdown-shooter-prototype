using System.Collections.Generic;
using Spells.Projectiles;
using UnityEngine;

namespace Helper
{
    public static class SpellLoader
    {
        private const string FILE_PATH = "Spells/Projectiles/";
        private static Dictionary<string, Projectile> spells = new(); // eventually change Projectile to Spell class.

        public static Projectile GetProjectile(string name)
        {
            if (spells.TryGetValue(name, out Projectile _projectile)) return _projectile; // if spell is already in dictionary return said spell
            Projectile _newProjectile = Resources.Load<Projectile>(FILE_PATH + name); // if not in dictionary load it from Resources
            spells.Add(name, _newProjectile); // then add it to dictionary
            return _newProjectile; // and return the newly created spell.
        }
    }
}