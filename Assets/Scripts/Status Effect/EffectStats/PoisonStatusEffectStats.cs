using UnityEngine;

namespace Status_Effect.EffectStats
{
    [CreateAssetMenu(fileName = "PoisonStatusEffect", menuName = "Status Effects/Poison Status Effect Stats")]
    public class PoisonStatusEffectStats : BaseStatusEffectStats
    {
        [field: SerializeField, Min(0f)] public float TickInterval { get; private set; }
        [field: SerializeField] public uint Damage { get; private set; }
    }
}