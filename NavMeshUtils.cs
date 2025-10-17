using UnityEngine;
using UnityEngine.AI;

public static class NavMeshUtils 
{
    public static bool IsOnNavMesh(Vector3 position)
    {
        return NavMesh.SamplePosition(position, out NavMeshHit hit, 0.5f, NavMesh.AllAreas);
    }

    public static Vector3 GetSlidingDirection(Vector3 currentPosition, Vector3 moveDirection)
    {
        if (NavMesh.Raycast(currentPosition, currentPosition + moveDirection, out NavMeshHit hit, NavMesh.AllAreas))
        {
            // Calculate the sliding direction based on the hit normal
            Vector3 slideDirection = Vector3.ProjectOnPlane(moveDirection, hit.normal);
            return slideDirection.normalized;
        }

        // If no edge is hit, retain the original movement
        return moveDirection;
    }
}
