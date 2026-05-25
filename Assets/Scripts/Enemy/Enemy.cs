using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected Rigidbody2D _rigidbody2D;
    [HideInInspector] public Animator _animator; 
    public CapsuleCollider2D _capsuleCollider;
    [HideInInspector] public PhysicsCheck _physicsCheck;
    [HideInInspector] public Transform _transform;
    [HideInInspector] public Character _character;
    /// <summary>
    /// 移动速度
    /// </summary>
    [Header("基本数据")] public float normalSpeed;

    /// <summary>
    /// 追击速度
    /// </summary>
    public float chaseSpeed;

    /// <summary>
    /// 当前速度
    /// </summary>
    public float currentSpeed;

    /// <summary>
    /// 面朝方向
    /// </summary>
    public Vector3 faceDir;

    public float hurtForce;
    protected Transform attacker;

    /// <summary>
    /// 中心点偏移量
    /// </summary>
    [Header("检测")] public Vector2 centerOffset;
    /// <summary>
    /// 检测尺寸
    /// </summary>
    public Vector2 checkSize;
    /// <summary>
    /// 距离
    /// </summary>
    public float checkDistance;
    /// <summary>
    /// 检测图层
    /// </summary>
    public LayerMask attackLayer;

    [Header("计时器")] public float waitTime;

    public float waitTimeCounter;

    public bool wait;
    [Header("丢失目标计时器")]
    public float lostTime;

    public float lostTimeCounter;

    [Header("状态")] public bool isHurt;
    public bool isDead;

    protected BaseState currentState;
    /// <summary>
    /// 巡逻状态
    /// </summary>
    protected BaseState patrolState;

    /// <summary>
    /// 追击状态
    /// </summary>
    protected BaseState chaseState;
    protected virtual void Awake()
    {
       Init();
    }

    private void OnEnable()
    {
        currentState = patrolState;
        currentState.OnEnter(this);
    }

    protected virtual void Init()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _capsuleCollider = GetComponent<CapsuleCollider2D>();
        _physicsCheck = GetComponent<PhysicsCheck>();
        _transform = GetComponent<Transform>();
        _character = GetComponent<Character>();
        currentSpeed = normalSpeed;

        // waitTimeCounter = waitTime;
    }
    
    private void Update()
    {
        faceDir = new Vector3(-_transform.localScale.x, 0, 0);
        currentState.LogicUpdate();
        TimeConter();
    }


    private void FixedUpdate()
    {
        if (!isHurt && !isDead && !wait)
            Move();
        currentState.PhysicsUpdate();
    }

    private void OnDisable()
    {
        currentState.OnExit();
    }

    public virtual void Move()
    {
        _rigidbody2D.velocity = new Vector2(currentSpeed * faceDir.x * Time.deltaTime, _rigidbody2D.velocity.y);
    }

    public void TimeConter()
    {
        if (wait)
        {
            waitTimeCounter -= Time.deltaTime;
            if (waitTimeCounter <= 0)
            {
                wait = false;
                waitTimeCounter = waitTime;
                _transform.localScale = new Vector3(faceDir.x, 1, 1);
            }
        }

        if (!FoundPlayer()&&lostTimeCounter>0)
        {
            lostTimeCounter -= Time.deltaTime;
        }else if (FoundPlayer())
        {
            lostTimeCounter = lostTime;
        }
    }

    /// <summary>
    /// 检测敌人面前有无玩家
    /// </summary>
    /// <returns></returns>
    public bool FoundPlayer()
    {
        return Physics2D.BoxCast(_transform.position + (Vector3)centerOffset, checkSize, 0, faceDir, checkDistance,
            attackLayer);
    }

    /// <summary>
    /// 切换状态
    /// </summary>
    public void SwitchState(NPCState state)
    {
        var newState = state switch
        {
            NPCState.Patrol=>patrolState,
            NPCState.Chase=>chaseState,
            _=>null
        };
        currentState.OnExit();
        currentState = newState;
        currentState.OnEnter(this);
    }
    
    #region 事件

    
    public void OnTakeDamage(Transform attackTrans)
    {
        attacker = attackTrans;
        //转身
        if (attackTrans.position.x - _transform.position.x > 0)
        {
            _transform.localScale = new Vector3(-1, 1, 1);
        }
        if (attackTrans.position.x - _transform.position.x < 0)
        {
            _transform.localScale = new Vector3(1, 1, 1);
        }
        //受伤被击退
        isHurt = true;
        _animator.SetTrigger("hurt");
        Vector2 dir = new Vector2(_transform.position.x - attackTrans.position.x, 0).normalized;
        _rigidbody2D.velocity = new Vector2(0,_rigidbody2D.velocity.y);
        // _rigidbody2D.AddForce(dir * hurtForce, ForceMode2D.Impulse);
        // isHurt = false;

        StartCoroutine(OnHurt(dir));
    }

    IEnumerator OnHurt(Vector2 dir)
    {
        _rigidbody2D.AddForce(dir * hurtForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.5f);
        // yield return null;
        isHurt = false;
    }

    public void OnDie()
    {
        _capsuleCollider.enabled = false;
        _animator.SetBool("dead",true);
        isDead = true;
    }

    public void DestroyAfterAnimation()
    {
        Destroy(this.gameObject);
    }
    #endregion

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position + (Vector3)centerOffset + new Vector3(checkDistance * -transform.localScale.x, 0),
            0.2f);
    }
}
