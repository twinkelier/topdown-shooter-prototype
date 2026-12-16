using UnityEngine;

namespace Spells.Projectiles
{
    public interface IProjectile
    {
        float Cast(float mana);
        void OnImpact(Collider2D obj); // change this to something like IDamageable or ICollidable or something like that
    }
}
