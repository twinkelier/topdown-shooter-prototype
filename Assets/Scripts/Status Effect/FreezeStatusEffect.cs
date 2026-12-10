using UnityEngine;

[CreateAssetMenu(menuName = "Status Effect/Freeze Status Effect")]
public class FreezeStatusEffect : StatusEffectBase
{
    [System.NonSerialized] private float savedMoveSpeed;
    public override void Activate(Enemy enemy)
    {
        if (enemy.MoveSpeed != 0) savedMoveSpeed = enemy.MoveSpeed;
        enemy.MoveSpeed = 0;
        Debug.Log($"frozen: {enemy.name}");
    }
}