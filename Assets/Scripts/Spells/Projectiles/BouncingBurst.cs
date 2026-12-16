using UnityEngine;

namespace Spells.Projectiles
{
    public class BouncingBurst : Projectile
    {
        [SerializeField, Tooltip("Decreases the velocity each bounce")] private float decreaseBounciness = 1.25f;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy") || collision.CompareTag("Walls"))
            {
                OnImpact(collision);
            }
        }

        public override void OnImpact(Collider2D obj)
        {
            if (obj.TryGetComponent(out IHealth _health)) // if object has health do damage to object.
            {
                _health.TakeDamage(this.damage);
                print("boom u dealt damage baby");
                FizzleOut();
            }
            else // if object doesn't have health bounce!
            {
                //bounce
                Bounce(obj);
            }
        }

        private void Bounce(Collider2D obj)
        {
            rb.velocity /= decreaseBounciness; // decrease velocity each bounce
            rb.velocity = Vector3.Reflect(rb.velocity, obj.Distance(rb.GetComponent<Collider2D>()).normal);
        }

        protected override void FizzleOut()
        {
            Destroy(this.gameObject);
        }
    }
}