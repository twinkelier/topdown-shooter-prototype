using Mono.Cecil.Cil;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatusEffectManager : MonoBehaviour
{
    [SerializeField] private Enemy enemy; // PLEASE CHANGE THIS TO SOMETHING MORE GENERIC LIKE STATS.
    private HashSet<StatusEffectSO> statusEffects = new HashSet<StatusEffectSO>();

    public void AddStatusEffect(StatusEffectSO statusEffect)
    {
        //if (statusEffects.TryGetValue(statusEffect, out StatusEffectSO newStatusEffect) && statusEffect.isStackable)
        //{
        //    newStatusEffect.CurrentStack += 1;
        //    newStatusEffect.CurrentDuration = newStatusEffect.Duration;
        //    return;
        //}
        //statusEffects.Add(statusEffect);

        if (!statusEffects.Contains(statusEffect) || statusEffect.isStackable)
        {
            statusEffects.Add(statusEffect); // replaces status effect in hashset. This resets the duration.
            statusEffect?.HitEffect(enemy);
        }
    }

    private void Update()
    {
        OnTickEffect();
        RemoveExpiredEffects();
    }

    private void OnTickEffect()
    {
        foreach (var _effect in statusEffects)
        {
            if (Time.timeSinceLevelLoad >= _effect.NextTickTime)
            {
                _effect.TickEffect(enemy);
                _effect.NextTickTime = Time.timeSinceLevelLoad + _effect.TickInterval;
            }

            //if (Time.timeSinceLevelLoad >= _effect.CurrentDuration)
            //{
            //    _effect.ExitEffect(enemy);
            //    statusEffects.Remove(_effect);
            //}
        }
    }

    private void RemoveExpiredEffects()
    {
        statusEffects.RemoveWhere(s =>
        {
            s.ExitEffect(enemy);
            return Time.timeSinceLevelLoad >= s.CurrentDuration;
        });
    }
}

//// based on https://www.reddit.com/r/gamedev/s/DAVWWmNbSm

//[RequireComponent(typeof(Enemy))] // change this to something more generic eventually
//public class NEWStatusEffectManager : MonoBehaviour
//{
//    [SerializeField] private List<StatusEffectSO> statusEffects;
//    [SerializeField] private Enemy enemy; //CHANGE THIS TO SOMETBHING MORE GENERIC PLEASE

//    private void Awake()
//    {
//        enemy = GetComponent<Enemy>();
//    }

//    public void AddEffect(StatusEffectSO effect)
//    {
//        if (statusEffects.Find(x => x.EffectCode == effect.EffectCode) && effect.Stackable == false) return; // finds a status effect where the effectcode is the same as the effect.EffectCode
//        //if (statusEffects.Find(x => x.GetType() == effect.GetType()) && effect.Stackable == false) return; // finds a status effect where the effectcode is the same as the effect.EffectCode
//        statusEffects.Add(effect);
//        effect.EntryEffect?.Invoke(enemy);
//    }

//    private void Update()
//    {
//        OnTickEffect();
//        RemoveExpiredEffects();
//    }

//    public void OnTickEffect()
//    {
//        foreach (var effect in statusEffects)
//        {
//            if (effect.TickEffect != null) // would be stupid to do a tick with no tick effect
//            {
//                if (Time.timeSinceLevelLoad >= effect.NextTickTime)
//                {
//                    effect.TickEffect?.Invoke(enemy);
//                    effect.NextTickTime = Time.timeSinceLevelLoad + effect.TickInterval;
//                }
//            }
//        }
//    }

//    public void RemoveExpiredEffects()
//    {
//        foreach (var effect in statusEffects.ToList())
//        {
//            if (effect.CanExpire == false) continue;
//            if (Time.timeSinceLevelLoad >= effect.CurrentTime)
//            {
//                effect.ExitEffect?.Invoke(enemy);
//                statusEffects.Remove(effect);
//            }
//        }
//    }

//    public void RemoveEffect(StatusEffectSO.StatusEffectCode code)
//    {
//        foreach (var effect in statusEffects.ToList())
//        {
//            if (effect.EffectCode.Equals(code))
//            {
//                statusEffects.Remove(effect);
//                effect.ExitEffect?.Invoke(enemy);
//                return;
//            }
//        }
//    }
//}