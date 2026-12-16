using UnityEngine;

namespace Spells
{
    [CreateAssetMenu(fileName = "Spell", menuName = "Spells/SpellData")]
    public class SpellData : ScriptableObject
    {
        [field: SerializeField, Min(0)] public int Damage { get; private set; }
        [field: SerializeField, Min(0)] public float Speed { get; private set; }
        [field: SerializeField, Min(1)] public int ManaDrain { get; private set; }
        [field: SerializeField, Min(0f)] public float CastDelay { get; private set; }
        [field: SerializeField, Min(.1f)] public float LifeTime { get; private set; }
        [field: SerializeField, Min(0)] public float Radius { get; private set; }
        [field: SerializeField] public UnityEngine.Events.UnityEvent LifeTimeTrigger { get; private set; }
    
    }
}
