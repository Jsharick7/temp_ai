using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class AbilityUIManager : MonoBehaviour
{
    [SerializeField] List<AbilityButton> AbilityButtons = new List<AbilityButton>();
    //Buttons from 0 -> 6 = Q/E/R/F/Atk1/Atk2/Space
    GameObject player;
    HeroAttack attkScript;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");   
        if(player)
        {
            attkScript = player.GetComponent<HeroAttack>();
            //attkScript.InitAttackUI(this);
        }
    }


    //public void SetAbilityButtonStats(int index, float coolDown, Sprite icon)
    //{
    //    //AbilityButtons[index].buttonInit(icon, coolDown);
    //}

    public void TriggerAbilityButton(int index)
    {
        Debug.Log("using Ability " + index.ToString());
        AbilityButtons[index].UseAbility();
    }
}
