using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class HeroXPBar : MonoBehaviour
{
    private HeroStats heroStats;
    private Slider slider;
    private int xpToLevel;
    private TextMeshProUGUI xpNumbers;

    void Start()
    {
        // Find the owning player's hero (client-side)
        if (NetworkManager.Singleton.IsClient)
        {
            foreach (var playerObject in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
            {
                if (playerObject.IsOwner && playerObject.GetComponent<HeroMove>() != null)
                {
                    heroStats = playerObject.GetComponent<HeroStats>();
                    if (heroStats != null)
                    {
                        heroStats.xpBar = this;
                    }
                    break;
                }
            }
        }

        // Initialize UI components with null checks
        xpToLevel = heroStats != null ? heroStats.GetXPToNextlevel() : 0;
        slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.maxValue = xpToLevel;
            slider.value = heroStats != null ? heroStats.currentExperience : 0;
        }
        xpNumbers = GetComponentInChildren<TextMeshProUGUI>();
        if (xpNumbers != null && slider != null)
        {
            xpNumbers.text = slider.value + "/" + xpToLevel;
        }
        else if (xpNumbers != null)
        {
            xpNumbers.text = "0/0"; // Fallback text if heroStats or slider is null
        }
    }

    public void UpdateXPBar(int currentXP)
    {
        if (slider != null && heroStats != null)
        {
            StartCoroutine(XpBarSlide(slider.value, currentXP));
        }
    }

    public void LevelUp(int currentXP, int newXpToLevel)
    {
        if (slider != null && xpNumbers != null)
        {
            slider.value = currentXP;
            xpToLevel = newXpToLevel;
            xpNumbers.text = slider.value + "/" + xpToLevel;
            slider.maxValue = newXpToLevel;
        }
    }

    IEnumerator XpBarSlide(float currentXP, int newXpValue)
    {
        if (slider == null) yield break;

        float timer = 0f;
        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            float t = timer / 0.5f; // Normalize t to 0-1 over 0.5 seconds
            slider.value = Mathf.Lerp(currentXP, newXpValue, t);
            if (xpNumbers != null)
            {
                xpNumbers.text = Mathf.RoundToInt(slider.value) + "/" + xpToLevel;
            }
            yield return null;
        }

        slider.value = newXpValue; // Ensure final value is exact
        if (xpNumbers != null)
        {
            xpNumbers.text = newXpValue + "/" + xpToLevel;
        }
    }
}