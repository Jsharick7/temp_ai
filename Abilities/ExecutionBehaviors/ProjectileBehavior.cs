using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileBehavior", menuName = "Execution Behaviors/Projectile")]
public class ProjectileBehavior : ExecutionBehavior
{
    private PoolManager objectPool;

    public event Action<ExecutionBehavior> AwaitUserCircle;
    public event Action<ExecutionBehavior> ExecutionWasCompleted;

    public void Execute( GameObject caster)
    {

        Debug.Log("special fireball");
    }

    public void Initialize(AbilityData abilityData)
    {
        throw new NotImplementedException();
    }
}


