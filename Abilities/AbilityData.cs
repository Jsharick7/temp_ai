using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "NewAbilityData", menuName = "ScriptableObjects/AbilityData")]
public class AbilityData : ScriptableObject
{
    //Because interfaces cannot be assigned in SO's, we'll use AllSpecialAbilities dictionary to look up
    //based on AbilityName and level as compound key
    public AbilityName abilityName;
    public int level;
    public float manaCost;
    public float cooldown;
    public Sprite icon;
    //Because the behaviors are created dynamically in the AllSpecialAbilities dictionary, 
    //particles or any Assets that are assigned in the editor can be organized here, as we 
    //can't place them directly on their own scripts.  Use whichever you need.
    //Optional ground cast cirlce sprite here?
    public GameObject castHeroParticles;
    public GameObject castProjectileParticles;
    public GameObject castGroundParticles;


}

public enum AbilityName {
    //add here
    HolyCircle,
    Stomp
}
