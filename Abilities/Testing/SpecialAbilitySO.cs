using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newAbility",menuName ="ScriptableObjects/AbilitySO")]
public abstract class SpecialAbilitySO : ScriptableObject
{
    public int level;
    public string name;
    public string description;
    public Texture2D icon;
    public int mana;
    public float cooldown;


    public virtual void CallAbility(GameObject caster)
    {
       Debug.LogError("Ability data or execution behavior missing.");
    }
}
