using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAttackBehavior 
{
    void Init(Transform target, Animator anim);
    void Attack();
}
