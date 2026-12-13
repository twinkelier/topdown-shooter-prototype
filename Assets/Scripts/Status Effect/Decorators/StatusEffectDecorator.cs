using System;
using Status_Effect.Effects;
using Status_Effect.EffectStats;
using UnityEngine;

namespace Status_Effect.Decorators
{
    public abstract class StatusEffectDecorator : IStatusEffect
    {
        protected float duration;

        float IStatusEffect.Duration => duration;

        protected readonly IStatusEffect effect; // readonly because after initialization this value shouldn't be changed!

        public abstract string EffectName { get; }

        public StatusEffectDecorator(IStatusEffect effect)
        {
            this.effect = effect;

            var stats = StatEffectLoader.GetStats<BaseStatusEffectStats>(EffectName);

            duration = stats.Duration;
        }

        public virtual void OnApply()
        {
            //throw new NotImplementedException();
        }

        public virtual void OnTick(float dt)
        {
            //throw new NotImplementedException();
        }

        public virtual void OnExpire()
        {
            //throw new NotImplementedException();
        }
    }
}
