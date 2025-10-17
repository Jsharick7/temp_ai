using System;
using UnityEngine;

public interface ExecutionBehavior
{
    public void Initialize(AbilityData abilityData);
    public void Execute(GameObject caster);
    public event Action<ExecutionBehavior> ExecutionWasCompleted;



}