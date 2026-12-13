using UnityEngine;

namespace Status_Effect.EffectStats
{
    [CreateAssetMenu(fileName = "Base Status Effect Stats", menuName = "Status Effects/Base Status Effect Stats")]
    public class BaseStatusEffectStats : ScriptableObject
    {
        [field: SerializeField, Min(0f)] public float Duration { get; private set; }
    }
}
