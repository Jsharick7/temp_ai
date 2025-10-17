using UnityEngine;

public class NormalMelee : MonoBehaviour, IAttackBehavior
{
    private Animator anim;

    public void Init(Transform target, Animator animator)
    {
        anim = animator;
    }

    public void Attack()
    {
        anim.SetTrigger("attack1");
              
    }
}
