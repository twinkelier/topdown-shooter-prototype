//using System;
//using UnityEngine;

//[CreateAssetMenu(menuName = "Status Effect/Poison Status Effect")]
//public class PoisonStatusEffectSo : StatusEffectBase
//{
//    public override void Activate(Enemy enemy)
//    {
//        Debug.Log($"ID: {GetInstanceID()}, Name: {this.name}");
//    }

//    //[SerializeField] private int damageOverTime;

//    //protected override void OnEnable()
//    //{
//    //    //EntryEffect += (Enemy e) =>
//    //    //{
//    //    //    if (e)
//    //    //    {
//    //    //        // here i could spawn in some kind of cool green on hit effect too
//    //    //    }
//    //    //};
//    //    TickEffect += DoPoisonDamage;
//    //}

//    //protected override void OnDisable()
//    //{
//    //    TickEffect = null;
//    //}

//    //private void DoPoisonDamage(Enemy enemy)
//    //{
//    //    IHealth _health = enemy.gameObject.GetComponent<IHealth>();
//    //    _health.TakeDamage(damageOverTime);
//    //    Debug.Log($"<color=green>{damageOverTime} POISON DAMAGE from {this.ID}</color>");
//    //}
//}
