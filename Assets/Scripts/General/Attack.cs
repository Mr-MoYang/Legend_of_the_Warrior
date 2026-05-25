using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻击属性及触发伤害
/// </summary>
public class Attack : MonoBehaviour
{
    /// <summary>
    /// 伤害值
    /// </summary>
    public int damage;

    /// <summary>
    /// 攻击范围
    /// </summary>
    public float attackRange;
    /// <summary>
    /// 攻击频率
    /// </summary>
    public float attackRate;

    private void OnTriggerStay2D(Collider2D other)
    {
        other.GetComponent<Character>()?.TakeDamage(this);
    }
}
