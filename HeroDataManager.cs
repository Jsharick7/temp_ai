using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public static class HeroDataManager
{
    public static int goldTotal;
    public static int spiritShardTotal; 
    public static int sealTotal;

    public static string heroName;
    public static int heroLevel;    
    public static int heroMaxHealth;
    public static int heroMaxMana;
    public static float heroHealthRegen;
    public static float heroManaRegen;
    public static float heroMoveSpeed;
    public static float heroPAttack;
    public static float heroMAttack;
    public static float heroAttkSpeed;
    public static float heroDefense;
    public static int heroXP;
    public static int heroAbilityPoints;

    public static int keys;
    public static int healthPotions;
    public static int manaPotions;

    public static int CheckMax(int qty)
    {
        if(qty > 9)
        {
            return 9;
        }
        else
        {
            return qty;
        }
    }
}
