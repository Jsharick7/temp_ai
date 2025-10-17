using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllSpecialAbilities
{

    public static readonly Dictionary<AbilityName, Dictionary<int, ExecutionBehavior>> allBehaviors =
        new Dictionary<AbilityName, Dictionary<int, ExecutionBehavior>> {
            {
                AbilityName.HolyCircle, new Dictionary<int, ExecutionBehavior> {{1, new HolyCircle1()}}
            },
            {
                AbilityName.Stomp, new Dictionary<int, ExecutionBehavior> {{1, new Stomp1()}}
            }
        };
    
}
