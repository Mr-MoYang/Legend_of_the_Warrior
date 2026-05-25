using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FadeCanvas : MonoBehaviour
{
    [Header("事件监听")] public FadeEventSO fadeEvent;
    /// <summary>
    /// 淡入淡出图片
    /// </summary>
    public Image fadeCanvas;


    private void OnEnable()
    {
        fadeEvent.OnEventRaised+=OnFadeEvent;
    }

    private void OnDisable()
    {
        fadeEvent.OnEventRaised -= OnFadeEvent;
    }

    /// <summary>
    /// 淡入淡出
    /// </summary>
    /// <param name="color"></param>
    /// <param name="duration"></param>
    private void OnFadeEvent(Color color,float duration,bool fadeIn)
    {
        fadeCanvas.DOBlendableColor(color, duration);
    }
}
