using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatUIDisplayManager : MonoBehaviour
{
    [SerializeField] List<TextMeshProUGUI> statValues = new List<TextMeshProUGUI>(); 
    //0.EXP/ 1.Level/ 2.Health/ 3.HRegen/ 4.Mana/ 5.MRegen/ 6.Speed/ 7.PAtk/ 8.MAtk/ 9.AtkSpeed/ 10.Def

    void Start()
    {
        //updateStatDisplay();
    }
    private void OnEnable()
    {
        //updateStatDisplay();
    }
    public void updateStatDisplay()
    {
        statValues[0].text = HeroDataManager.heroXP.ToString();
        statValues[1].text = HeroDataManager.heroLevel.ToString();
        statValues[2].text = HeroDataManager.heroMaxHealth.ToString();
        statValues[3].text = HeroDataManager.heroHealthRegen.ToString();
        statValues[4].text = HeroDataManager.heroMaxMana.ToString();
        statValues[5].text = HeroDataManager.heroManaRegen.ToString();
        statValues[6].text = HeroDataManager.heroMoveSpeed.ToString();
        statValues[7].text = HeroDataManager.heroPAttack.ToString();
        statValues[8].text = HeroDataManager.heroMAttack.ToString();
        statValues[9].text = HeroDataManager.heroAttkSpeed.ToString();
        statValues[10].text = HeroDataManager.heroDefense.ToString();
    }
}
