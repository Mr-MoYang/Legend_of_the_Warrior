using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 数据管理雷
/// </summary>
// [DefaultExecutionOrder(-100)]
public class DataManager : MonoBehaviour
{
    public static DataManager instance;

    [Header("时间监听")] public VoidEventSo saveDataEvent; 
    public VoidEventSo loadDataEvent;
    
    public List<ISaveable> saveableList = new List<ISaveable>();

    public Data saveDada;
        private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }else
            Destroy(this.gameObject);

        saveDada = new Data();
    }

    private void OnEnable()
    {
        saveDataEvent.OnEventRaised += Save;
        loadDataEvent.OnEventRaised += Load;
    }

    private void OnDestroy()
    {
        saveDataEvent.OnEventRaised -= Save;
        loadDataEvent.OnEventRaised -= Load;
    }

    private void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Load();
        }
    }

    /// <summary>
    /// 注册
    /// </summary>
    /// <param name="saveable"></param>
    public void RegisterSaveData(ISaveable saveable)
    {
        if (!saveableList.Contains(saveable))
            saveableList.Add(saveable); 
    }

    /// <summary>
    /// 注销
    /// </summary>
    /// <param name="saveable"></param>
    public void UnRegisterSaveData(ISaveable saveable)
    {
        saveableList.Remove(saveable);
    }

    /// <summary>
    /// 保存数据
    /// </summary>
    public void Save()
    {
        foreach (var saveable in saveableList)
        {
            saveable.GetSaveData(saveDada);
        }

        foreach (var VARIABLE in saveDada.characterPosDict)
        {
            Debug.Log(VARIABLE.Key+"   "+VARIABLE.Value);
        }
        foreach (var VARIABLE in saveDada.floatSaveData)
        {
            Debug.Log(VARIABLE.Key+"   "+VARIABLE.Value);
        }
    }

    /// <summary>
    /// 加载保存数据
    /// </summary>
    public void Load()
    {
        foreach (var saveable in saveableList)
        {
            saveable.LoadData(saveDada);
        }
        foreach (var VARIABLE in saveDada.floatSaveData)
        {
            Debug.Log(VARIABLE.Key+"   "+VARIABLE.Value);
        }
    }
}
