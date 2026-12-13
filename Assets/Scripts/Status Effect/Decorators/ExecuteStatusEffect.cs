using Status_Effect.Effects;
using Status_Effect.EffectStats;
using UnityEngine;

namespace Status_Effect.Decorators
{
    public class ExecuteStatusEffect : StatusEffectDecorator
    {
        public readonly uint HealthToExecute;

        public ExecuteStatusEffect(IStatusEffect effect) : base(effect)
        {
            var stats = StatEffectLoader.GetStats<ExecuteStatusEffectStats>(EffectName);
            duration = stats.Duration;

            HealthToExecute = stats.HealthToExecute;
            Debug.Log($"{EffectName} tries to executes unit when health is lower than {HealthToExecute} after {duration} seconds");
        }

        public override string EffectName => "ExecuteStatusEffect";

        public override void OnApply()
        {
            base.OnApply();
            Debug.Log("i am execute");
        }
    }
}