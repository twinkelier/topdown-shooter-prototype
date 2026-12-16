using System;
using UnityEngine;

namespace Spells.Projectiles
{
    public class Fireball : Projectile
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
            if (obj.GetComponent<IHealth>() != null)
            {
                FizzleOut();
            }
        }

        protected override void FizzleOut()
        {
            Explode(); // also explode when lifetime has run out
            Destroy(this.gameObject);
        }

        private void Explode()
        {
            Collider2D[] _results = Physics2D.OverlapCircleAll(transform.position, this.radius); // get all colliders in radius
            foreach (var _result in _results)
            {
                if (_result.TryGetComponent<IHealth>(out var _health)) // deal damage to every object with IHealth
                {
                    _health.TakeDamage(damage);
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, this.radius);
        }
    }
}