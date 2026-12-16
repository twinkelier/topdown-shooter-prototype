using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spells.Projectiles
{
    public class SpitterBolt : Projectile
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                OnImpact(collision);
            }
        }

        public override void OnImpact(Collider2D obj)
        {
            if (obj.TryGetComponent(out IHealth _health)) // deals damage to object
            {
                _health.TakeDamage(this.damage);
                print("boom u dealt damage baby");
                FizzleOut();
            }
        }

        protected override void FizzleOut()
        {
            Destroy(this.gameObject);
        }
    }
}