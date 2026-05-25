using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour,IInteractable
{
    private SpriteRenderer _spriteRenderer;
    public Sprite openSprite;
    public Sprite closeSprite;
    /// <summary>
    /// 是否打开状态
    /// </summary>
    public bool isDone;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        _spriteRenderer.sprite = isDone ? openSprite : closeSprite;
        // ISaveable saveable = this;
        // saveable.RegisterSaveData();
    }

    // private void OnDestroy()
    // {
    //     ISaveable saveable = this;
    //     saveable.RegisterSaveData();
    // }

    public void TriggerAction()
    {
        Debug.Log("你触发了按钮交互事件，正在为你跳转场景，请稍等…………");
        if (!isDone)
        {
            OpenChest();
        }
    }

    /// <summary>
    /// 打开
    /// </summary>
    private void OpenChest()
    {
        _spriteRenderer.sprite = openSprite;
        isDone = true;
        this.gameObject.tag = "Untagged";
    }

    // public DataDefinition GetDataID()
    // {
    //     return GetComponent<DataDefinition>();
    // }
    //
    // public void GetSaveData(Data data)
    // {
    //     if (data.boolSaveData.ContainsKey(GetDataID().ID))
    //     {
    //         data.boolSaveData[GetDataID().ID] = isDone;
    //     }
    //     else
    //     {
    //         data.boolSaveData.Add(GetDataID().ID, isDone);
    //     }
    // }
    //
    // public void LoadData(Data data)
    // {
    //     if (data.boolSaveData.ContainsKey(GetDataID().ID))
    //     {
    //         isDone = data.boolSaveData[GetDataID().ID];
    //
    //         TriggerAction();
    //     }
    // }
}
