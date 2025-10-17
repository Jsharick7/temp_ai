using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AOEDamageBehavior", menuName = "Execution Behaviors/AOE Damage")]
public class AOEDamageBehavior : ExecutionBehavior
{
    public event Action<ExecutionBehavior> AwaitUserCircle;
    public event Action<ExecutionBehavior> ExecutionWasCompleted;

    public void Execute(GameObject caster)
    {
        // Logic for AOE damage
    }

    public void Initialize(AbilityData abilityData)
    {
        throw new NotImplementedException();
    }
}
