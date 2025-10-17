using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoNothing : MonoBehaviour, IMoveBehavior
{
    void IMoveBehavior.Init(EnemyDataSO eData, Animator anim)
    {
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
    }

    void IMoveBehavior.Move(EnemyDataSO enemyData, Transform target)
    {
    }
}
