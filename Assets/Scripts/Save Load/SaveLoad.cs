using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class SaveLoad : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("loadGameEvent")] [Header("广播")] public VoidEventSo saveGameEvent;
    [Header("变量参数")]
    public SpriteRenderer spriteRenderer;
    public GameObject lightObjj;
    public Sprite darkSprite;
    public Sprite lightSprite;
    public bool isDone;
    private void OnEnable()
    {
        spriteRenderer.sprite = isDone ? lightSprite : darkSprite;
        lightObjj.SetActive(isDone);
    }

    public void TriggerAction()
    {
        if (!isDone)
        {
            isDone = true;
            spriteRenderer.sprite = lightSprite;
            lightObjj.SetActive(true);
            //TODO 保存数据
            saveGameEvent.RaiseEvent();
                
            this.gameObject.tag = "Untagged";
        }
    }
}
