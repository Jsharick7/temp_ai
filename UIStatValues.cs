using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIStatValues : MonoBehaviour
{
    public enum UIStat
    {
        Experience,
        Level,
        PDamage,
        MDamage,
        Health,
        Defense,
        Cooldown,
        Mana,
        MoveSpeed,
        AttkSpeed,
        CritChance,
        CritDamage
    }
    [SerializeField]
    private UIStat stat;
    private TextMeshProUGUI valueText;
    private HeroStats heroStats;

    private void Awake()
    {
        heroStats = GameObject.FindGameObjectWithTag("Player").GetComponent<HeroStats>();
        valueText = GetComponent<TextMeshProUGUI>();
        UpdateValues();
    }
    private void OnEnable()
    {
        if (heroStats == null)
        {
            heroStats = GameObject.FindGameObjectWithTag("Player").GetComponent<HeroStats>();
        }
        if (valueText == null)
        {
            valueText = GetComponent<TextMeshProUGUI>();

        }
        UpdateValues();
    }

    public void UpdateValues()
    {

        switch (stat)
        {
            case UIStat.Experience:
                valueText.text = heroStats.currentExperience.ToString();
                break;
            case UIStat.Level:
                valueText.text = heroStats.currentLevel.ToString();
                break;
            case UIStat.PDamage:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.PhysicalDamage).ToString();
                break;
            case UIStat.MDamage:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.MagicDamage).ToString();
                break;
            case UIStat.Health:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.Health).ToString();
                break;
            case UIStat.Defense:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.Defense).ToString();
                break;
            case UIStat.Cooldown:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.Cooldown).ToString();
                break;
            case UIStat.Mana:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.Mana).ToString();
                break;
            case UIStat.MoveSpeed:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.MoveSpeed).ToString();
                break;
            case UIStat.AttkSpeed:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.AttackSpeed).ToString();
                break;
            case UIStat.CritChance:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.CritChance).ToString();
                break;
            case UIStat.CritDamage:
                valueText.text = heroStats.GetAttribute(CharacterData.AttributeType.CritMultiplier).ToString();
                break;
        }

                    


    }
}
