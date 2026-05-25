using System;
using System.Collections;
using System.Collections.Generic;
using TMPro.SpriteAssetUtilities;
using UnityEngine;

public class Data
{
    /// <summary>
    /// 储存坐标
    /// </summary>
    public Dictionary<string, Vector3> characterPosDict = new Dictionary<string, Vector3>();

    /// <summary>
    /// 储存所有float值（例如玩家的血量）
    /// </summary>
    public Dictionary<string, float> floatSaveData = new Dictionary<string, float>();
    
    public Dictionary<string, bool> boolSaveData = new Dictionary<string, bool>();

    public string sceneToSave;

    public void SaveGameScene(GameSceneSO savedScene)
    {
        sceneToSave = JsonUtility.ToJson(savedScene);
    }

    public GameSceneSO GetSavedScene()
    {
        var newScene = ScriptableObject.CreateInstance<GameSceneSO>();
        JsonUtility.FromJsonOverwrite(sceneToSave, newScene);
        return newScene;
    }
}
