using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportPoint : MonoBehaviour,IInteractable
{
    public SceneLoadEventSO loadEventSo;
    /// <summary>
    /// 下一个场景
    /// </summary>
    public GameSceneSO SceneToGO;
    /// <summary>
    /// 切换场景坐标
    /// </summary>
    public Vector3 positionToGo;
    public void TriggerAction()
    {
        loadEventSo.RaiseLoadRequestEvent(SceneToGO,positionToGo,true);
    }
}
