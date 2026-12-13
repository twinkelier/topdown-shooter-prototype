using Status_Effect.EffectStats;
using UnityEngine;

namespace Status_Effect.Effects
{
    [CreateAssetMenu(fileName = "ExecuteStatusEffect", menuName = "Status Effects/Execute Status Effect Stats")]
    public class ExecuteStatusEffectStats : BaseStatusEffectStats
    {
        [field: SerializeField] public uint HealthToExecute { get; private set; }
    }
}