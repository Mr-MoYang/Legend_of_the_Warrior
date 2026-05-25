using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 物理检测
/// </summary>
public class PhysicsCheck : MonoBehaviour
{
    private CapsuleCollider2D _capsuleCollider2D;

    /// <summary>
    /// 是否在地面
    /// </summary>
    [Header("检测状态")] public bool isGround;

    public bool manual;

    /// <summary>
    /// 左边碰撞体
    /// </summary>
    public bool touchLeftWall;

    /// <summary>
    /// 右边碰撞体
    /// </summary>
    public bool touchRightWall;

    /// <summary>
    /// 中心点偏移量
    /// </summary>
    [Header("检测参数")] public Vector2 bottomOffset;


    public Vector2 leftOffset;

    [FormerlySerializedAs("rightffset")] public Vector2 rightOffset;

    /// <summary>
    /// 范围检测
    /// </summary>
    public float checkPaduis;

    /// <summary>
    /// 碰撞图层
    /// </summary>
    public LayerMask groundLayer;

    private void Awake()
    {
        _capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        if (!manual)
        {
            rightOffset = new Vector2(_capsuleCollider2D.bounds.size.x / 2 + _capsuleCollider2D.offset.x,
                _capsuleCollider2D.bounds.size.y / 2);
            leftOffset = new Vector2(-rightOffset.x, rightOffset.y);
        }
    }

    private void Update()
    {
        Check();
    }

    /// <summary>
    /// 检测
    /// </summary>
    public void Check()
    {
        isGround = Physics2D.OverlapCircle(
            (Vector2)transform.position + new Vector2(bottomOffset.x * transform.localScale.x, bottomOffset.y),
            checkPaduis, groundLayer);
        touchLeftWall = Physics2D.OverlapCircle(
            (Vector2)transform.position + new Vector2(leftOffset.x , leftOffset.y),
            checkPaduis, groundLayer);
        touchRightWall =
            Physics2D.OverlapCircle(
                (Vector2)transform.position + new Vector2(rightOffset.x , rightOffset.y),
                checkPaduis, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            (Vector2)transform.position + new Vector2(bottomOffset.x * transform.localScale.x, bottomOffset.y),
            checkPaduis);
        Gizmos.DrawWireSphere(
            (Vector2)transform.position + new Vector2(leftOffset.x , leftOffset.y),
            checkPaduis);
        Gizmos.DrawWireSphere(
            (Vector2)transform.position + new Vector2(rightOffset.x , rightOffset.y),
            checkPaduis);
    }
}
