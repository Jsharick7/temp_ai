using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CharacterData;

public class HeroStats : MonoBehaviour
{
    public CharacterData characterData;
    [SerializeField]
    ParticleSystem levelUpParticle;
    [SerializeField]
    List<GameObject> powerUpEffects = new List<GameObject>();

    private int[] statValues; //0-Str, 1-Con, 2-Int, 3-Agi, 4-Luck
    private int[] attributeValues; //0-PDam, 1-MDam, 2-HP, 3-Def, 4-CD, 5-Mana, 6-MSpd, 7-AtkSpd, 8-CritCh, 9-CritDam

    private int statCount;
    private int attrCount;

    public int currentExperience;
    public int currentLevel;
    private int xpToNextlevel;
    public HeroXPBar xpBar;

    HeroHealth healthScript;


    public int GetXPToNextlevel()
    {
        return xpToNextlevel;
    }

    private void Awake()
    {
        statCount = System.Enum.GetValues(typeof(CharacterData.StatType)).Length;
        attrCount = System.Enum.GetValues(typeof(CharacterData.AttributeType)).Length;
        currentLevel = 1;
        xpToNextlevel = XPSystem.GetXPRequiredForNextLevel(currentLevel);
        statValues = new int[statCount];
        attributeValues = new int[attrCount];
        characterData.initStatMatrix();
        healthScript = GetComponent<HeroHealth>();
        InitializeStats();
        RecalculateAttributes();
    }

    /// <summary>Sets multipliers manually for demo or runtime setup.</summary>
    private void InitializeStats()
    {
        for (int i = 0; i < statCount; i++)
            statValues[i] = characterData.baseStats[i];
    }

    public void IncreaseStat(CharacterData.StatType stat, int amount)
    {
        statValues[(int)stat] += amount;
        RecalculateAttributes();
        if (healthScript != null)
        {
            healthScript.UpdateHealthStats();
        }
    }

    private void RecalculateAttributes()
    {
        for (int i = 0; i < attrCount; i++)
            attributeValues[i] = 0;

        for (int statIndex = 0; statIndex < statCount; statIndex++)
        {
            int statVal = statValues[statIndex];
            for (int attrIndex = 0; attrIndex < attrCount; attrIndex++)
            {
                int bonus = characterData.statToAttributeMatrix[statIndex, attrIndex] * statVal;
                attributeValues[attrIndex] += bonus;
            }
        }
    }

    public int GetAttribute(CharacterData.AttributeType attr)
    {
        return attributeValues[(int)attr];
    }

    public void IncreaseAttribute(CharacterData.AttributeType stat, int amount)
    {
        StartCoroutine(TempStatIncrease(stat, amount));
    }

    IEnumerator TempStatIncrease(CharacterData.AttributeType type, int qty)
    {
        GameObject effect = null;
        attributeValues[(int)type] += qty;
        Debug.Log("Increased " + type + "to " + attributeValues[(int)type]);
        switch (type)
        {
            case AttributeType.Defense:
                effect = Instantiate(powerUpEffects[(int)type], transform);
                break;
        }
        yield return new WaitForSeconds(25);
        if (effect != null)
        {
            StartCoroutine(EffectFlash(effect));
        }
        yield return new WaitForSeconds(5);
        Destroy(effect);
        attributeValues[(int)type] -= qty;
        Debug.Log("Reset " + type + "to " + attributeValues[(int)type]);


    }
    IEnumerator EffectFlash(GameObject effect)
    {
        int flashTimes = 20;
        bool isOn = false;
        for (int i = 0; i < flashTimes; i++)
        {
            effect.gameObject.SetActive(isOn);
            isOn = !isOn;
            yield return new WaitForSeconds(.25f);
        }
    }
    public int GetStat(CharacterData.StatType stat)
    {
        return statValues[(int)stat];
    }

    public void GetXP(int XP)
    {
        currentExperience += XP;
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        if (xpBar != null)
        {
            if (currentExperience >= xpToNextlevel)
            {
                LevelUp();
            }
            else
            {
                xpBar.UpdateXPBar(currentExperience);
            }
        }
    }
    private void LevelUp()
    {
        currentExperience -= xpToNextlevel;
        currentLevel++;
        xpToNextlevel = XPSystem.GetXPRequiredForNextLevel(currentLevel);
        xpBar.LevelUp(currentExperience, xpToNextlevel);
        if (levelUpParticle != null)
        {
            levelUpParticle.Play();
            levelUpParticle.gameObject.GetComponent<AudioSource>()?.Play();
        }

        for (int i = 0; i < statValues.Length; i++)
        {
            statValues[i]++;
        }
        RecalculateAttributes();

        if (healthScript != null)
        {
            healthScript.UpdateHealthStats();
        }

    }
}
