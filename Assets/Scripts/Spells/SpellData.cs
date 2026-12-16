using UnityEngine;

namespace Spells
{
    [CreateAssetMenu(fileName = "Spell", menuName = "Spells/SpellData")]
    public class SpellData : ScriptableObject
    {
        [field: SerializeField, Min(0), Tooltip("Amount of damage the spell does to other units")] public int Damage { get; private set; }
        [field: SerializeField, Min(0), Tooltip("Speed of the spells movement")] public float Speed { get; private set; }
        [field: SerializeField, Min(1), Tooltip("How much mana it drains after being casted")] public int ManaDrain { get; private set; }
        [field: SerializeField, Min(0f), Tooltip("Delay after casting")] public float CastDelay { get; private set; }
        [field: SerializeField, Min(.1f), Tooltip("How long the spell is 'alive' for")] public float LifeTime { get; private set; }
        [field: SerializeField, Min(0), Tooltip("Radius of spell")] public float Radius { get; private set; }
        [field: SerializeField, Tooltip("Gets called after lifetime hits 0")] public UnityEngine.Events.UnityEvent LifeTimeTrigger { get; private set; }
    }
}
