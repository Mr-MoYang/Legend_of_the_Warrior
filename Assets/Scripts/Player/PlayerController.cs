using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    /// <summary>
    /// 输入系统
    /// </summary>
    public PlayerInputController inputController;
    private PhysicsCheck _physicsCheck;
    private Rigidbody2D _rigidbody2D;
    private Animator adim;
    private PlayerAnimation _playerAnimation;
    private CapsuleCollider2D _capsuleCollider;
    public PlayerStatBar playerStatBar;
    [Header("物理材质")]
    public PhysicsMaterial2D wall;
    public PhysicsMaterial2D Nomal;


    [Header("监听事件")] public SceneLoadEventSO sceneLoadEvent;
    public VoidEventSo loadDataEvent;
    public VoidEventSo afterSceneLoadedEvent;
    /// <summary>
    /// 速度
    /// </summary>
    [Header("基本数据")]
    public float speed = 260;
    /// <summary>
    /// 储存键盘上按下键值
    /// </summary>
    public Vector2 inputDirection;
    /// <summary>
    /// 跳跃力
    /// </summary>
    public float jumpForce = 16.5f;
    /// <summary>
    /// 受伤力
    /// </summary>
    public float hurtForce;

    /// <summary>
    /// 滑铲力
    /// </summary>
    public float slidingForce;
    [Header("人物状态")]
    public bool isShift=false;
    /// <summary>
    /// 死亡
    /// </summary>
    public bool isDead;
    /// <summary>
    /// 受伤
    /// </summary>
    public bool isHurt;
    /// <summary>
    /// 攻击
    /// </summary>
    public bool isAttach;

    private AudioDefination _audioDefination;
    /// <summary>
    /// 能量条
    /// </summary>
    public float maxPower;
    public float currentPower;
    public float powerValue;
    private void Awake()
    {
        currentPower = maxPower;
        
        inputController = new PlayerInputController();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _physicsCheck = GetComponent<PhysicsCheck>();
        _playerAnimation = GetComponent<PlayerAnimation>();
        adim = GetComponent<Animator>();
        _capsuleCollider = GetComponent<CapsuleCollider2D>();
        _audioDefination = GetComponent<AudioDefination>();
        
        inputController.Gameplay.Jump.started += Jump;
        inputController.Gameplay.Attach.started += PlayerAttach;
         inputController.Gameplay.Shift.started += Shift;
    }

    private void OnEnable()
    {
        inputController.Enable();
        sceneLoadEvent.LoadRequestEvent += OnLoadEvent;
        afterSceneLoadedEvent.OnEventRaised += OnAfterSceneLoadedEvent;
        loadDataEvent.OnEventRaised += OnLoadDataEvent;
    }

    private void OnDisable()
    {
        inputController.Disable(); sceneLoadEvent.LoadRequestEvent -= OnLoadEvent;
        afterSceneLoadedEvent.OnEventRaised -= OnAfterSceneLoadedEvent;
        loadDataEvent.OnEventRaised -= OnLoadDataEvent;
    }

  

    /// <summary>
    /// 场景加载结束之后启动控制
    /// </summary>
    private void OnAfterSceneLoadedEvent()
    {
        inputController.Gameplay.Enable();
    }
    private void OnLoadDataEvent()
    {
        isDead = false;
    }
    /// <summary>
    /// 场景加载过程停止控制
    /// </summary>
    /// <param name="arg0"></param>
    /// <param name="arg1"></param>
    /// <param name="arg2"></param>
    private void OnLoadEvent(GameSceneSO arg0, Vector3 arg1, bool arg2)
    {
        inputController.Gameplay.Disable();
    }

    private void Update()
    {
        inputDirection = inputController.Gameplay.Move.ReadValue<Vector2>();
        CheckState();
    }

    private void FixedUpdate()
    {
        if (!isHurt && !isAttach&&!isShift)
            Move();
    }

    private void Move()
    {
        _rigidbody2D.velocity = new Vector2(inputDirection.x * speed * Time.deltaTime,_rigidbody2D.velocity.y);

        int faceDir = (int)transform.localScale.x;

        this.transform.localScale = new Vector3(inputDirection.x != 0 ? Mathf.Sign(inputDirection.x) : faceDir, 1, 1);
    }
    
    /// <summary>
    /// 跳跃按钮事件
    /// </summary>
    /// <param name="obj"></param>
    private void Jump(InputAction.CallbackContext obj)
    {
        if (_physicsCheck.isGround)
        {
            _rigidbody2D.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
            _audioDefination.PlayAudioClip();
        }
    }
    
    /// <summary>
    /// 玩家攻击事件
    /// </summary>
    private void PlayerAttach(InputAction.CallbackContext obj)
    {
        isAttach = true;
        _playerAnimation.PlayAttach();
    }

    /// <summary>
    /// 滑铲
    /// </summary>
    /// <param name="obj"></param>
    private void Shift(InputAction.CallbackContext obj)
    {
        if(currentPower - powerValue > 0)
        {
            if (_physicsCheck.isGround && !isShift)
            {
                isShift = true;
                currentPower -= powerValue;
                playerStatBar.OnPowerChange(currentPower / maxPower);
                _rigidbody2D.AddForce(transform.localScale.x * transform.right * slidingForce, ForceMode2D.Impulse);
            }
        }
    }

    /// <summary>
    /// 受伤击退
    /// </summary>
    /// <param name="attack"></param>
    public void GetHurt(Transform attack)
    {
        isHurt = true;
        _rigidbody2D.velocity = Vector2.zero;
        Vector2 dir = new Vector2((transform.position.x - attack.transform.position.x), 0).normalized;
        _rigidbody2D.AddForce(dir * hurtForce, ForceMode2D.Impulse);
    }

    public void PlayerDead()
    {
        isDead = true;
        inputController.Gameplay.Disable();
        // Destroy(this.gameObject);
        this.gameObject.SetActive(false);
    }

    /// <summary>
    /// 设置摩檫力
    /// </summary>
    private void CheckState()
    {
        _capsuleCollider.sharedMaterial = isAttach ? Nomal : wall;
    }

}
