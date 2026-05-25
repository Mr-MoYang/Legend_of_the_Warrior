using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 淡入淡出事件
/// </summary>
[CreateAssetMenu(menuName = "Event/FadeEventSO")]
public class FadeEventSO : ScriptableObject
{
    public UnityAction<Color, float, bool> OnEventRaised;
    /// <summary>
    /// 逐渐变黑
    /// </summary>
    /// <param name="duration">时间</param>
    public void FadeIn(float duration)
    {
        RaisedEvent(Color.black, duration,true);
    }

    /// <summary>
    /// 实现
    /// </summary>
    /// <param name="color"></param>
    /// <param name="duration"></param>
    public void RaisedEvent(Color color, float duration,bool fadeIn)
    {
        OnEventRaised?.Invoke(color,duration,fadeIn);
    }
    /// <summary>
    /// 逐渐透明
    /// </summary>
    /// <param name="duration"></param>
    public void FadeOut(float duration)
    {
        RaisedEvent(Color.clear, duration,false);
    }
}
