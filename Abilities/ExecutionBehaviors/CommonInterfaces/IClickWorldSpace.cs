using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IClickWorldSpace
{
    public event Action<ExecutionBehavior> AwaitUserCircle;
    public event Action<ExecutionBehavior> LocationWasClicked;

    public void ClickedExecution(Vector3 positionClicked);

}
