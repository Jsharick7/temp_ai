using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILocalAOE  
{
    float aoeRange {  get; set; }
    Transform player {  get; set; }
    string targetType { get; set; }

    void AoeAbility();

    //Calling "target" as it may be friendly in concrete implementation
    void Effect(GameObject target);
}
