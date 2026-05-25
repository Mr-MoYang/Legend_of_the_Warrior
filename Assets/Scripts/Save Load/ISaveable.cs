using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public interface ISaveable
{
    DataDefinition GetDataID();
    /// <summary>
    /// 注册
    /// </summary>
    void RegisterSaveData()
    {
        DataManager.instance.RegisterSaveData(this);
    }

    /// <summary>
    /// 取消注销
    /// </summary>
    void UnRegisterSaveData()=>DataManager.instance.UnRegisterSaveData(this);

    /// <summary>
    /// 传递消息
    /// </summary>
    void GetSaveData(Data data);

    /// <summary>
    /// 读取
    /// </summary>
    void LoadData(Data data);
}
