using UnityEngine;

public class AudioManager : MonoBehaviour
{
 /// <summary>
 /// 背景音乐
 /// </summary>
 public AudioSource BGMSource;

 public AudioSource FXSource;

 [Header("监听事件")] public PlayAudioEventSO FXEvent;
 public PlayAudioEventSO BGMEvent;

 private void OnEnable()
 {
  FXEvent.OnEventRaised += OnFXEvent;
  BGMEvent.OnEventRaised += OnBGMEvent;
 }

 private void OnDisable()
 {
  FXEvent.OnEventRaised -= OnFXEvent;
  BGMEvent.OnEventRaised -= OnBGMEvent;
 }

 private void OnBGMEvent(AudioClip arg0)
 {
  BGMSource.clip = arg0;
  BGMSource.Play();
 }

 private void OnFXEvent(AudioClip arg0)
 {
  FXSource.clip = arg0;
  FXSource.Play();
 }
}
