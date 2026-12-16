using System.Collections;
using UnityEngine;

namespace Spells.Projectiles
{
    public abstract class Projectile : MonoBehaviour, IProjectile
    {
        [field: SerializeField] public SpellData SpellData { get; private set; }
        protected int damage => SpellData.Damage;
        protected float speed => SpellData.Speed;
        protected int manaDrain => SpellData.ManaDrain;
        public float CastDelay => SpellData.CastDelay;/*{ get; protected set; }*/
        protected float radius => SpellData.Radius;
        protected float lifeTime => SpellData.LifeTime;
        protected UnityEngine.Events.UnityEvent lifeTimeTrigger => SpellData.LifeTimeTrigger;

        protected Rigidbody2D rb;

        /// <summary>
        /// Casts spell and returns mana after drainage
        /// </summary>
        /// <param name="mana"></param>
        /// <returns></returns>
        public virtual float Cast(float mana)
        {
            rb = GetComponent<Rigidbody2D>();
            rb.velocity = transform.up * speed;

            StartCoroutine(UpdateLifeTime());
            return mana - manaDrain;
        }

        /// <summary>
        /// Anything that happens on impact 
        /// </summary>
        /// <param name="obj"></param>
        public abstract void OnImpact(Collider2D obj);

        private IEnumerator UpdateLifeTime()
        {
            yield return new WaitForSeconds(lifeTime);
            FizzleOut();
        }

        // gets called after lifetime is over.
        protected abstract void FizzleOut();
    }
}