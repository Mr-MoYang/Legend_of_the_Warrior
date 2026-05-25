using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SceneLoader : MonoBehaviour,ISaveable
{
   [Header("事件监听")] public SceneLoadEventSO loadEventSo;
   public VoidEventSo newGameEvent;
   /// <summary>
   /// 获取摄像机边界事件
   /// </summary>
   [Header("获取摄像机边界事件")]
   public VoidEventSo afterSceneLoadedEvent;
  [Header("广播")]
   public FadeEventSO fadeEvent;
   public SceneLoadEventSO unSceneLoadEvent;
   [Header("玩家位置")]
   public Transform playTransform;
   /// <summary>
   /// 渐入渐出等待时间
   /// </summary>
   [Header("渐入渐出等待时间")]
   public float fadeDuration;

   [Header("初始化位置")]
   public Vector3 firstPosition;

   public Vector3 menuPosition;
   
   [Header("下一场景位置")]
   private Vector3 positionToGO;
   private bool fadeScreen;

   private bool isLoading;
   
   
   private GameSceneSO sceneToLoad;
   /// <summary>
   /// 第一个场景
   /// </summary>
   [Header("场景")]
   public GameSceneSO firstLoadScene;

   public GameSceneSO menuLoadScene;
   /// <summary>
   /// 当前加载场景
   /// </summary>
   [SerializeField]private GameSceneSO currentLoadScene;
   private void Awake()
   {
      // Addressables.LoadSceneAsync(firstLoadScene.sceneReference, LoadSceneMode.Additive);
      // currentLoadScene = firstLoadScene;
      // currentLoadScene.sceneReference.LoadSceneAsync(LoadSceneMode.Additive, true);
      
   }

   private void Start()
   {
      // NewGame();
      loadEventSo.RaiseLoadRequestEvent(menuLoadScene,menuPosition,true);
   }

   private void NewGame()
   {
      sceneToLoad = firstLoadScene;
      // OnLoadRequestEvent(sceneToLoad,firstPosition,true);
      loadEventSo.RaiseLoadRequestEvent(sceneToLoad,firstPosition,true);
   }
   private void OnEnable()
   {
      loadEventSo.LoadRequestEvent += OnLoadRequestEvent;
      newGameEvent.OnEventRaised += NewGame;
      ISaveable saveable = this;
      saveable.RegisterSaveData();
   }

   private void OnDisable()
   {
      loadEventSo.LoadRequestEvent -= OnLoadRequestEvent;
      newGameEvent.OnEventRaised -= NewGame;
      ISaveable saveable = this;
      saveable.UnRegisterSaveData();
   }
   /// <summary>
   /// 场景加载事件
   /// </summary>
   /// <param name="LocationToLoad"></param>
   /// <param name="posToGo"></param>
   /// <param name="arg2"></param>
   private void OnLoadRequestEvent(GameSceneSO LocationToLoad, Vector3 posToGo, bool arg2)
   {
      if(isLoading)
         return;
      isLoading = true;
      sceneToLoad = LocationToLoad;
      positionToGO = posToGo;
      fadeScreen = arg2;
     // Addressables.LoadSceneAsync(arg0.sceneReference, LoadSceneMode.Additive);
     if (currentLoadScene != null)
        StartCoroutine(UnLoadPreviousScene());
     else
        LoadNewScene();
   }

   /// <summary>
   /// 卸载当前场景
   /// </summary>
   /// <returns></returns>
   private IEnumerator UnLoadPreviousScene()
   {
      if (fadeScreen)
      {
         //逐渐变黑
         fadeEvent.FadeIn(fadeDuration);
      }
      yield return new WaitForSeconds(fadeDuration);
     
      unSceneLoadEvent.RaiseLoadRequestEvent(sceneToLoad,positionToGO,true);
      //卸载场景
      yield return currentLoadScene.sceneReference.UnLoadScene();
      
      playTransform.gameObject.SetActive(false);
      //加载新场景
      LoadNewScene();
   }

   /// <summary>
   /// 加载新场景
   /// </summary>
   private void LoadNewScene()
   {
      var loadingOption = sceneToLoad.sceneReference.LoadSceneAsync(LoadSceneMode.Additive, true);
      //场景加载后时间
      loadingOption.Completed += OnLoadCompleted;
   }

   /// <summary>
   /// 场景加载完成后
   /// </summary>
   /// <param name="obj"></param>
   private void OnLoadCompleted(AsyncOperationHandle<SceneInstance> obj)
   {
      currentLoadScene = sceneToLoad;
      playTransform.position = positionToGO;
      playTransform.gameObject.SetActive(true);
      if (fadeScreen)
      {
         fadeEvent.FadeOut(fadeDuration);
      }

      isLoading = false;
      if (currentLoadScene.sceneType != SceneType.Menu)
         //场景加载完获取相机边界
         afterSceneLoadedEvent.RaiseEvent();
   }

   public DataDefinition GetDataID()
   {
      return GetComponent<DataDefinition>();
   }

   public void GetSaveData(Data data)
   {
      data.SaveGameScene(currentLoadScene);
   }

   public void LoadData(Data data)
   {
      var playerID = playTransform.GetComponent<DataDefinition>().ID;
      if(data.characterPosDict.ContainsKey(playerID))
      {
         positionToGO = data.characterPosDict[playerID];
         sceneToLoad = data.GetSavedScene();


         OnLoadRequestEvent(sceneToLoad, positionToGO, true);
      }
   }
}

