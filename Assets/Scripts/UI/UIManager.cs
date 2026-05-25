using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [Header("事件监听")] public CharacterEventSO healthEventSo;
    public SceneLoadEventSO unloadedSceneEvent;

    [Header("重新开始事件")] 
    public VoidEventSo loadDataEvent;

    public VoidEventSo gameOverEvent;
    // public 
    public PlayerStatBar playerStatBar;
    [Header("组件")] 
    public GameObject gameOverPanel;
    public GameObject restartBtn;
    private void OnEnable()
    {
        healthEventSo.OnEventRaised += OnHealthEvent;
        unloadedSceneEvent.LoadRequestEvent += OnUnLoadedSceneEvent;
        loadDataEvent.OnEventRaised += OnLoadDataEvent;
        gameOverEvent.OnEventRaised += OnGameOverEvent;
    }

    private void OnDisable()
    {
        healthEventSo.OnEventRaised -= OnHealthEvent;
        unloadedSceneEvent.LoadRequestEvent -= OnUnLoadedSceneEvent;
        loadDataEvent.OnEventRaised -= OnLoadDataEvent;
        gameOverEvent.OnEventRaised -= OnGameOverEvent;
    }

    private void OnGameOverEvent()
    {
        gameOverPanel.SetActive(true);
        //按钮默认选中
       // EventSystem.current.SetSelectedGameObject(restartBtn);
    }

    private void OnLoadDataEvent()
    {
        gameOverPanel.SetActive(false);
    }

    private void OnUnLoadedSceneEvent(GameSceneSO arg0, Vector3 arg1, bool arg2)
    {
        playerStatBar.gameObject.SetActive(arg0.sceneType != SceneType.Menu);
    }

    private void OnHealthEvent(Character character)
    {
        var persentage = character.currentHealth / character.maxHealth;
        playerStatBar.OnHealthChange(persentage);
    }
}
