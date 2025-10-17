using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IMoveBehavior 
{
    //Refactor enemyData out of move. We'll initialize all in init, bc we need the values there. and we dont need to pass extra data each call.
    void Move(EnemyDataSO enemyData, Transform target);
    void Init(EnemyDataSO eData, Animator anim);
}
