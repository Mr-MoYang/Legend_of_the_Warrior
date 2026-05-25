using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 场景加载事件
/// </summary>
[CreateAssetMenu(menuName = "Event/ScendLoadEventSO")]
public class SceneLoadEventSO : ScriptableObject
{
    /// <summary>
    /// 切换场景事件
    /// </summary>
    public UnityAction<GameSceneSO, Vector3, bool> LoadRequestEvent;

    /// <summary>
    /// 切换场景事件
    /// </summary>
    /// <param name="locationToLoad">指定场景</param>
    /// <param name="posToGOm">切换场景人物出生点坐标</param>
    /// <param name="fadeScreen">是否渐入渐出</param>
    public void RaiseLoadRequestEvent(GameSceneSO locationToLoad,Vector3 posToGOm ,bool fadeScreen)
    {
        LoadRequestEvent?.Invoke(locationToLoad, posToGOm, fadeScreen);
    }
}

