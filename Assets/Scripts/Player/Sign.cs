using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sign : MonoBehaviour
{
   
    private Animator anim;
    /// <summary>
    /// 交互提示
    /// </summary>
    public GameObject signSprite;

    private PlayerInputController _playerInput;
    /// <summary>
    /// 能否交互
    /// </summary>
    private bool canPress;

    /// <summary>
    /// 是否已经交互完成
    /// </summary>
    private bool isTurn;
    /// <summary>
    /// 获取每个能交互的物体摁键交互事件
    /// </summary>
    private IInteractable targetItem;

    private AudioDefination audioDefination;
    private void Awake()
    {
        anim = signSprite.GetComponent<Animator>();
        _playerInput = new PlayerInputController();
        _playerInput.Enable();
    }
    private void Update()
    {
        signSprite.GetComponent<SpriteRenderer>().enabled = canPress;
        // signSprite.SetActive(canPress);
    }
    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
        _playerInput.Gameplay.Confirm.started += OnConfirm;
    }

    private void OnDisable()
    {
        canPress=false;
    }

    private void OnConfirm(InputAction.CallbackContext obj)
    {
        if (canPress)
        {
            targetItem?.TriggerAction();
            audioDefination.PlayAudioClip();
            canPress = false;
        }
    }

    private void OnActionChange(object obj, InputActionChange actionChange)
    {
        //检测切换设备并且时候摁下
        if (actionChange != InputActionChange.ActionStarted) return;
        //获取连接上的设备
        var d = ((InputAction)obj).activeControl.device;
        switch (d.device)
        {
            case Keyboard:
                anim.Play("keyboard");
                break;
            //TODO 多个设备不通交互动画；
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            canPress = true;
            targetItem = other.GetComponent<IInteractable>();
            audioDefination = other.GetComponent<AudioDefination>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        canPress = false;
    }
}
