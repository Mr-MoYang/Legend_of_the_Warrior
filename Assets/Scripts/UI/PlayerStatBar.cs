using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatBar : MonoBehaviour
{
    public PlayerController playerController;
    /// <summary>
    /// 血量
    /// </summary>
    public Image healthImage;
    /// <summary>
    /// 受伤
    /// </summary>
    public Image healthDelayImage;
    /// <summary>
    /// 能量条
    /// </summary>
    public Image powerImage;

    public float powerReply;
    /// <summary>
    /// 血量百分比
    /// </summary>
    /// <param name="persentage">百分比curr/max</param>
    public void OnHealthChange(float persentage)
    {
        healthImage.fillAmount = persentage;
    }

    public void OnPowerChange(float persentage)
    {
        powerImage.fillAmount = persentage;
    }
    private void Update()
    {
        if (healthDelayImage.fillAmount > healthImage.fillAmount)
        {
            healthDelayImage.fillAmount -= Time.deltaTime;
        }
        if (!playerController.isShift && powerImage.fillAmount < 1)
        {
            powerImage.fillAmount += (float)(Time.deltaTime * powerReply);
            playerController.currentPower = playerController.maxPower * powerImage.fillAmount;
        }
    }
}
