using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 人物属性值计算
/// </summary>
public class Character : MonoBehaviour,ISaveable
{
    [Header("事件监听")] public VoidEventSo newGameEvent;
    [Header("基本属性")]
    public float maxHealth;

    public float currentHealth;

    [Header("受伤无敌")] 
    //无敌时间
    public float invulnerableDuration;
    /// <summary>
    /// 无敌时间计时器
    /// </summary>
    private float invulnerableCounter;

    /// <summary>
    /// 是否无敌状态
    /// </summary>
    /// <returns></returns>
    public bool invulnerable = false;

    public bool isSnail = false;

    public bool isShift;
    /// <summary>
    /// 受伤事件
    /// </summary>
    /// <returns></returns>
    public UnityEvent<Transform> OnTakeDamage;
    /// <summary>
    /// 死亡事件
    /// </summary>
    public UnityEvent OnDie;

    /// <summary>
    /// 广播受伤
    /// </summary>
    /// <returns></returns>
    public UnityEvent<Character> OnHealthChange;
    private void NewGame()
    {
        currentHealth = maxHealth;
        OnHealthChange?.Invoke(this);
    }

    private void OnEnable()
    {
        newGameEvent.OnEventRaised += NewGame;
        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }

    private void OnDisable()
    {
        newGameEvent.OnEventRaised -= NewGame;
        ISaveable saveable = this;
        saveable.UnRegisterSaveData();
    }

    private void Update()
    {
        if (invulnerable&&!isSnail)
        {
            invulnerableCounter -= Time.deltaTime;
            if (invulnerableCounter <= 0)
            {
                invulnerable = false;
            }
        }
    }

    /// <summary>
    /// 接收伤害
    /// </summary>
    /// <param name="???"></param>
    public void TakeDamage(Attack attack)
    {
        if(invulnerable) return;
        if(currentHealth-attack.damage>0)
        {
            currentHealth -= attack.damage;
            TriggerInvulnerable();
            //执行受伤
            OnTakeDamage?.Invoke(attack.transform);
        }
        else
        {
            currentHealth = 0;
            //TODO 玩家死亡
            Debug.Log("1");
            OnDie?.Invoke();
        }
        OnHealthChange?.Invoke(this);
    }
    /// <summary>
    /// 触发受伤无敌
    /// </summary>
    private void TriggerInvulnerable()
    {
        if (!invulnerable)
        {
            invulnerable = true;
            invulnerableCounter = invulnerableDuration;
        }
    }

   // /// <summary>
   // /// 遇到水立即死亡
   // /// </summary>
   //  /// <param name="other"></param>
   //  private void OnTriggerStay2D(Collider2D other)
   //  {
   //      if (other.CompareTag("Water"))
   //      {
   //          if(currentHealth>0)
   //          {
   //              currentHealth = 0;
   //              OnDie?.Invoke();
   //              OnHealthChange?.Invoke(this);
   //          }
   //      }
   //  }

    public DataDefinition GetDataID()
    {
        return GetComponent<DataDefinition>();
    }

    public void GetSaveData(Data data)
    {
        if(data.characterPosDict.ContainsKey(GetDataID().ID))
        {
            data.characterPosDict[GetDataID().ID] = transform.position;
            data.floatSaveData[GetDataID().ID + "血量"] = this.currentHealth;
        }
        else
        {
            data.characterPosDict.Add(GetDataID().ID,transform.position);
            data.floatSaveData.Add(GetDataID().ID + "血量", this.currentHealth);
            //data.floatSaveData.Add(GetDataID().ID + "能量", this.)
        }

        // if (data.characterPosDict.ContainsKey(GetDataID().ID))
        //     data.characterPosDict[GetDataID().ID] = transform.position;
        // else
        // {
        //     data.characterPosDict.Add(GetDataID().ID,transform.position);
        // }
    }

    public void LoadData(Data data)
    {
        if (data.characterPosDict.ContainsKey(GetDataID().ID))
        {
            transform.position = data.characterPosDict[GetDataID().ID];
            this.currentHealth=data.floatSaveData[GetDataID().ID + "血量"];
            
            //通知ui
            OnHealthChange?.Invoke(this);
        }
    }
}
