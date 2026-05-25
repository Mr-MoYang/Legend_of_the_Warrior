using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

/// <summary>
/// 相机控制脚本
/// </summary>
public class CameraControl : MonoBehaviour
{
    /// <summary>
    /// 设置相机大小
    /// </summary>
    private CinemachineConfiner2D confiner2D;

    /// <summary>
    /// 相机震动反馈API
    /// </summary>
    public CinemachineImpulseSource impulseSource;

    /// <summary>
    /// 监听受伤攻击时间让摄像机做出震动反馈
    /// </summary>
    public VoidEventSo cameraShaEvent;

    /// <summary>
    /// 获取摄像机边界事件
    /// </summary>
    [Header("获取摄像机边界事件")]
    public VoidEventSo afterSceneLoadedEvent;
    void Awake()
    {
        confiner2D = GetComponent<CinemachineConfiner2D>();
    }

    private void OnEnable()
    {
        cameraShaEvent.OnEventRaised += OnCameraShakeEvent;
        afterSceneLoadedEvent.OnEventRaised += OnAfterSceneLoadedEvent;
    }

    private void OnDisable()
    {
        cameraShaEvent.OnEventRaised -= OnCameraShakeEvent;
        afterSceneLoadedEvent.OnEventRaised -= OnAfterSceneLoadedEvent;
    }

    /// <summary>
    /// 获取相机边界事件
    /// </summary>
    private void OnAfterSceneLoadedEvent()
    {
        GetNewCameraBounds();
    }

    private void OnCameraShakeEvent()
    {
        impulseSource.GenerateImpulse();
    }

    //TODO 场景切换后更改
    // private void Start()
    // {
    //     GetNewCameraBounds();
    // }

    /// <summary>
    /// 切换场景获取，场景大小指定给相机
    /// </summary>
    void GetNewCameraBounds()
    {
        var obj = GameObject.FindGameObjectWithTag("Bounds");
        if(obj==null)
            return;
        
        confiner2D.m_BoundingShape2D = obj.GetComponent<Collider2D>();
        
        //跳转场景的时候清掉上一个场景大小的缓存，InvalidateCache清掉缓存函数
        confiner2D.InvalidateCache();
    }
}
