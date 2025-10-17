using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//allow execution behaviors to have time-based functions (cannot instantiate monobehaviors dynamically)
public interface ITickable 
{
    void Tick(float deltaTime);


}
