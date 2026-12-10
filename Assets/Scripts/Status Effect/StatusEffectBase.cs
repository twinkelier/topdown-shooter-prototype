using UnityEngine;

public abstract class StatusEffectBase : ScriptableObject
{
    //[field: SerializeField] public bool Stackable { get; protected set; }
    //[field: SerializeField] public bool CanExpire { get; protected set; }
    //[field: SerializeField] public float Duration { get; protected set; }
    //[System.NonSerialized] public float CurrentTime = 0f;

    public abstract void Activate(Enemy enemy); // change enemy to something more generic like stats that maybe retrieves all the interfaces or something.
}
