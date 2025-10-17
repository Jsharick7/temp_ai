using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//SHOULD BE CALLED RUN TO TARGET
public class WalkToTarget : MonoBehaviour, IMoveBehavior
{
    Animator anim;
    private NavMeshAgent agent;
    float setDestInterval = 0.75f;
    float counter = 0.75f;

    public void Init(EnemyDataSO enemyData, Animator anim)
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = enemyData.runSpeed;
        agent.isStopped = false;
        AnimatorUtils.SetSingleBool(anim, "isRunning");

    }
    public void Move(EnemyDataSO enemyData, Transform target)
    {
        counter += Time.deltaTime;
        NavMeshAgentUtility.EnsureAgentOnNavMesh(agent);
        //This gets expennsive if we do it every frame
        if (counter >= setDestInterval && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
            //Debug.Log("setting dest" + target.position);
            counter = 0;
        }
        Vector3 lookDirection = (target.position - transform.position).normalized;
        lookDirection.y = 0; // Keep the rotation on the horizontal plane
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, .1f);
        }


    }

}
