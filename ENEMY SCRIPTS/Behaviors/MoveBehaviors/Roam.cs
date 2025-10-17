using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Roam : MonoBehaviour, IMoveBehavior
{
    [SerializeField] private float roamRadius = 15f; // Maximum distance from the starting position
    [SerializeField] private float roamInterval = 3f; // Time between position changes
    [SerializeField] private float stoppingDistance = 0.3f; // Distance at which the character stops at the target
    private Rigidbody rb;
    private Vector3 startingPosition;
    private Vector3 targetPosition;
    private float timer;
    private Animator anim;
    private bool isMoving;
    private bool init = false;
    private NavMeshAgent agent;


    public void Init(EnemyDataSO eData, Animator anim)
    {
        //Debug.Log("Start of enemy Roam");
        AnimatorUtils.SetSingleBool(anim, "isRoaming");

        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();

        //if (NavMesh.SamplePosition(agent.transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        //{
        //    agent.Warp(hit.position);
        //    Debug.Log("Warping to navmesh");
        //}
        //else
        //{
        //    Debug.LogError("Agent cannot warp to NavMesh!!");
        //}

        agent.speed = eData.walkSpeed; 
        agent.stoppingDistance = stoppingDistance; 
        startingPosition = transform.position;
        timer = 0;
        init = true;
    }
    private void Update()
    {

        if (!isMoving)
            timer += Time.deltaTime;

        if (timer >= roamInterval)
        {
            timer -= Time.deltaTime;
            PickRandomTarget();
            timer = 0f;
        }

    }
    public void Move(EnemyDataSO enemyData, Transform target)
    {

        if (anim)
        {
            if (isMoving)
            {
                //anim.SetBool("isRoaming", true);
            }
            else
            {
                //anim.SetBool("isRoaming", false);
            }
        }
       // else { Debug.Log("No animator"); }
        if (isMoving) { MoveTowardsTarget(enemyData.walkSpeed); }

    }

    void PickRandomTarget()
    {
        // Pick a random point within a circle (2D plane)
        Vector2 randomPoint = Random.insideUnitCircle * roamRadius;
        targetPosition = startingPosition + new Vector3(randomPoint.x, 0, randomPoint.y);

        // Check if the random point is on the NavMesh
        if (NavMeshUtils.IsOnNavMesh(targetPosition))
        {
            agent.SetDestination(targetPosition);
        }
        else
        {
            targetPosition = startingPosition;
        }

        isMoving = true;
    }

    void MoveTowardsTarget(float moveSpeed)
    {
        //// Calculate direction to the target
        //Vector3 moveDirection = (targetPosition - transform.position).normalized;


        //Vector3 proposedPosition = transform.position + moveDirection * moveSpeed * Time.deltaTime;

        //if (NavMeshUtils.IsOnNavMesh(proposedPosition))
        //{
        //    transform.position = proposedPosition;
        //}
        //else
        //{
        //    Debug.Log("Adjusting dir on enemy roam");
        //    isMoving = false;

        //    //Vector3 adjustedDirection = NavMeshUtils.GetSlidingDirection(transform.position, moveDirection);
        //    //transform.position += adjustedDirection * moveSpeed * Time.deltaTime;
        //}


        ////rb.velocity = moveDirection * moveSpeed;

        //if (moveDirection != Vector3.zero) // Avoid errors when direction is zero
        //{
        //    transform.rotation = Quaternion.Slerp(
        //        transform.rotation,
        //        Quaternion.LookRotation(moveDirection),
        //        Time.deltaTime * moveSpeed // Smooth rotation speed
        //    );
        //}
        //// Check if the character has reached the target
        //if (Vector3.Distance(transform.position, targetPosition) <= stoppingDistance)
        //{
        //    isMoving = false;
        //}


        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            isMoving = false; 
            agent.isStopped = true; 
        }
        else
        {
            agent.isStopped = false; 
        }

        if (agent.velocity != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(agent.velocity),
                Time.deltaTime * moveSpeed 
            );
        }
    }

    private void OnDrawGizmos()
    {

        if (targetPosition != Vector3.zero)
        {
            Gizmos.color = Color.red; 
            Gizmos.DrawSphere(targetPosition, 0.5f); 
        }
    }
}
