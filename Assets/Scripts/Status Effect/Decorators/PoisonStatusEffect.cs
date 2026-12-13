using Status_Effect.Effects;
using Status_Effect.EffectStats;
using UnityEngine;

namespace Status_Effect.Decorators
{
    public class PoisonStatusEffect : StatusEffectDecorator
    {
        public readonly float TickInterval;
        private float nextTick;

        private uint damage;

        public PoisonStatusEffect(IStatusEffect effect) : base(effect)
        {
            var stats = StatEffectLoader.GetStats<PoisonStatusEffectStats>(EffectName);
            duration = stats.Duration;

            damage = stats.Damage;
            TickInterval = stats.TickInterval;
            Debug.Log($"{EffectName} does {damage} per {TickInterval} seconds for {duration} seconds");
        }

        public override string EffectName => "PoisonStatusEffect";

        public override void OnApply()
        {
            base.OnApply();
            Debug.Log("i am poison");
        }

        public override void OnTick(float dt)
        {
            
        }
    }
}