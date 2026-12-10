using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Status Effect/New Status Effect", order = -1)]
public /*abstract*/ class StatusEffectSO : ScriptableObject
{
    [field: SerializeField] public float Duration { get; private set; }
    [System.NonSerialized] public float CurrentDuration = 0f; // https://discussions.unity.com/t/resetting-a-scriptable-object/718311/4

    [field: SerializeField] public bool isStackable { get; private set; }

    [SerializeField] private StatusEffectBase[] onHitEffect;

    [SerializeField] private StatusEffectBase[] onTickEffect;
    [field: SerializeField] public float TickInterval { get; protected set; }
    [System.NonSerialized] public float NextTickTime = 0f;

    [SerializeField] private StatusEffectBase[] onExitEffect;

    //public delegate void ApplyEffect(Enemy enemy);

    //public ApplyEffect HitEffect { get; }
    //public ApplyEffect TickEffect { get; }
    //public ApplyEffect ExitEffect { get; }

    private void Awake()
    {
        CurrentDuration = Time.timeSinceLevelLoad + Duration;
    }

    public void HitEffect(Enemy enemy)
    {
        foreach (var effect in onHitEffect)
        {
            effect.Activate(enemy);
        }
    }

    public void TickEffect(Enemy enemy)
    {
        foreach (var effect in onTickEffect)
        {
            effect.Activate(enemy);
        }
    }

    public void ExitEffect(Enemy enemy)
    {
        foreach (var effect in onExitEffect)
        {
            effect.Activate(enemy);
        }
    }

    //[field: SerializeField] public bool isStackable { get; private set; }
    ////[SerializeField] private uint maxStack;
    ////[System.NonSerialized] public uint CurrentStack;

    //[field: SerializeField] public UnityEvent onHitEffect { get; private set; }
    //[field: SerializeField] public UnityEvent onTickEffect { get; private set; }
    //[field: SerializeField] public float Duration { get; private set; }
    //[System.NonSerialized] public float CurrentDuration;

    //[field: SerializeField] public UnityEvent onExitEffect { get; private set; }

    //public uint ID => (uint)GetInstanceID();

    //public enum StatusEffectCode
    //{
    //    FREEZE = 0,
    //    POISON = 1,
    //    HEALING = 2,
    //    STUN = 3,
    //    BLEED = 4,
    //}
    //public delegate void EffectApplicator(Enemy enemy); // change this to a reference that has everything this class needs to change the status of.

    //protected abstract void OnEnable();

    //protected abstract void OnDisable();

    //[field: SerializeField] public StatusEffectCode EffectCode { get; protected set; }

    //[field: SerializeField] public bool Stackable { get; protected set; }
    //[field: SerializeField] public bool CanExpire { get; protected set; }
    //[field: SerializeField] public float Duration { get; protected set; }
    //[System.NonSerialized] public float CurrentTime = 0f;

    //public EffectApplicator EntryEffect { get; protected set; }

    //public EffectApplicator TickEffect { get; protected set; }
    //[field: SerializeField] public float TickInterval { get; protected set; }
    //[System.NonSerialized] public float NextTickTime = 0f; // https://discussions.unity.com/t/resetting-a-scriptable-object/718311/4

    //public EffectApplicator ExitEffect { get; protected set; }
}
