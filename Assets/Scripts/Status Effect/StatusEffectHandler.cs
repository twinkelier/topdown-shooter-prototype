using System;
using Status_Effect.Decorators;
using Status_Effect.Effects;
using UnityEngine;

namespace Status_Effect
{
    public class StatusEffectHandler : MonoBehaviour
    {
        private void Awake()
        {
            IStatusEffect myEffect = new BaseStatusEffect();
            myEffect = new PoisonStatusEffect(myEffect);
            myEffect = new ExecuteStatusEffect(myEffect);
            myEffect.OnApply();
        }
    }
}