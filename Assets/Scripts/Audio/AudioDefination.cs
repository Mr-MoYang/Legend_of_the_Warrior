using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 音乐自定义脚本
/// </summary>
public class AudioDefination : MonoBehaviour
{
    public PlayAudioEventSO playAudioEvent;

    public AudioClip audioClip;
    public bool playOnEnable;

    private void OnEnable()
    {
        if(playOnEnable)
            PlayAudioClip();
    }

    public void PlayAudioClip()
    {
        playAudioEvent.RaiseEvent(audioClip);
    }
}
