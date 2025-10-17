using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CircleTarget : MonoBehaviour, IMoveBehavior
{
    private Transform heroTransform;
    private NavMeshAgent navAgent;
    private Animator anim;
    private float radius = 6.5f;
    float radiusVariation;
    float spaceBuffer = 3f;
    private float currentAngle = 0f;          // Current target angle on the circle (in degrees)
    private float moveInterval = 4f;          // Time between moves (seconds)
    private float moveTimer = 0f;             // Timer to track when to move next
    private bool movingClockwise = false;
    bool isMovingForAnimation = false;
    float currentHeroX;
    float currentHeroZ;
    Vector3 circlePos;

    void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.updateRotation = false; // We'll handle rotation manually
    }

    public void Init(EnemyDataSO enemyData, Animator anim)
    {
        this.anim = anim;

        if (navAgent != null)
        {
            navAgent.isStopped = true; // Start stopped until Move is called
        }
    }

    public void Move(EnemyDataSO enemyData, Transform heroTransform)
    {
        try
        {
            this.heroTransform = heroTransform;
            if (heroTransform == null) return;

            // Update move timer
            moveTimer -= Time.deltaTime;
            // Check if it's time to pick a new position
            if (moveTimer <= 0)
            {
                // Randomly choose direction (clockwise or counterclockwise)
                movingClockwise = Random.value < 0.5f;

                // Calculate new angle (45 to 80 degrees away)
                float angleOffset = Random.Range(45f, 100f);
                float newAngle = movingClockwise ? currentAngle - angleOffset : currentAngle + angleOffset;

                // Normalize angle to stay within 0-360 degrees
                currentAngle = NormalizeAngle(newAngle);
                //make position based off of the hero when the move was decided.
                currentHeroX = heroTransform.position.x;
                currentHeroZ = heroTransform.position.z;
                radiusVariation = Random.Range(-spaceBuffer, spaceBuffer);

                moveTimer = Random.Range(moveInterval, moveInterval + 3); // Reset timer

            }

            float targetRadius = radius + radiusVariation;
            // Calculate position on the circle based on currentAngle
            float x = currentHeroX + Mathf.Cos(currentAngle * Mathf.Deg2Rad) * targetRadius;
            float z = currentHeroZ + Mathf.Sin(currentAngle * Mathf.Deg2Rad) * targetRadius;
            circlePos = new Vector3(x, transform.position.y, z);

            // Recalculate if not on valid NavMesh
            if (NavMesh.SamplePosition(circlePos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                circlePos = hit.position; // Adjust to nearest valid NavMesh point
            }
            else
            {
                //Debug.LogWarning($"No valid NavMesh point found near {circlePos}");
                // Fallback: Move toward hero's position slightly
                Vector3 fallbackPos = Vector3.MoveTowards(transform.position, heroTransform.position, 1f);
                if (NavMesh.SamplePosition(fallbackPos, out NavMeshHit fallbackHit, 5f, NavMesh.AllAreas))
                {
                    circlePos = fallbackHit.position;
                }
            }

            // Set NavMeshAgent destination and enable movement
            navAgent.isStopped = false;
            navAgent.speed = enemyData.runSpeed;
            navAgent.SetDestination(circlePos);
            float distanceToTarget = Vector3.Distance(transform.position, circlePos);
            isMovingForAnimation = distanceToTarget >= 1f;

            if (anim != null)
            {
                AnimatorUtils.SetAnimationSpeedByDistance(anim, distanceToTarget);
            }

            UpdateAnimation();


            //// Rotation to face hero
            Vector3 lookDirection = (heroTransform.position - transform.position).normalized;
            lookDirection.y = 0;
            if (lookDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * enemyData.turnSpeed);
            }
        }
        catch
        {
            Debug.Log("catch");
        }
       

    }
    // Normalize angle to stay between 0 and 360 degrees
    private float NormalizeAngle(float angle)
    {
        while (angle >= 360f) angle -= 360f;
        while (angle < 0f) angle += 360f;
        return angle;
    }
    void UpdateAnimation()
    {
        if (anim != null)
        {
            if (isMovingForAnimation)
            {
                if (movingClockwise)
                {
                    AnimatorUtils.SetSingleBool(anim, "isStrafingLeft");
                }
                else
                {
                    AnimatorUtils.SetSingleBool(anim, "isStrafingRight");
                }
            }
            else
            {
                AnimatorUtils.ClearAllBools(anim);
            }
        }
    }

    //void OnDrawGizmos()
    //{
    //    if (heroTransform != null)
    //    {
    //        Gizmos.color = Color.yellow;
    //        Gizmos.DrawWireSphere(heroTransform.position, radius);
    //        Gizmos.color = Color.green;

    //        Gizmos.DrawWireCube(circlePos, new Vector3(1,1,1));
    //    }
    //}
}