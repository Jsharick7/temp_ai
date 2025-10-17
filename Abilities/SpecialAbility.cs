using UnityEngine;

public class SpecialAbility : MonoBehaviour
{
    public AbilityData abilityData;

    void Start()
    {

    }

    public void CallAbility(GameObject caster)
    {
        //if (abilityData != null && abilityData.executionBehavior != null)
        //{
        //    abilityData.executionBehavior.Execute(abilityData, caster);
        //}
        //else
        //{
        //    Debug.LogError("Ability data or execution behavior missing.");
        //}
    }
}