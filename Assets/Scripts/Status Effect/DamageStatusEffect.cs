using UnityEngine;

[CreateAssetMenu(menuName = "Status Effect/Damage Status Effect")]
public class DamageStatusEffect : StatusEffectBase
{
    [field: SerializeField] public uint Damage { get; private set; }
    public override void Activate(Enemy enemy)
    {
        enemy.GetComponent<IHealth>().TakeDamage((int)Damage);
        Debug.Log($"damaged: {enemy.name} for {Damage}");
    }
}