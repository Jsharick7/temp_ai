using UnityEngine;
using UnityEngine.AI;

public static class NavMeshAgentUtility
{
    /// <summary>
    /// Checks if the NavMeshAgent is on a NavMesh and warps it to the closest valid position if not.
    /// </summary>
    /// <param name="agent">The NavMeshAgent to check and reposition.</param>
    /// <param name="fallbackReference">Optional transform to use as a fallback position if no valid NavMesh point is found near the agent.</param>
    /// <param name="maxDistance">Maximum distance to search for a valid NavMesh point (default 5f).</param>
    /// <returns>True if the agent is on a NavMesh (or was successfully warped), false otherwise.</returns>
    public static bool EnsureAgentOnNavMesh(NavMeshAgent agent, Transform fallbackReference = null, float maxDistance = 5f)
    {
        if (agent == null)
        {
            Debug.LogError("NavMeshAgent is null!");
            return false;
        }

        // If the agent is not enabled, enable it temporarily to check position
        bool wasEnabled = agent.enabled;
        if (!wasEnabled)
        {
            agent.enabled = true;
        }
        
        // Check if the agent's current position is on a NavMesh
        if (NavMesh.SamplePosition(agent.transform.position, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
        {
            // If not exactly on the NavMesh, warp to the nearest valid point
            if (Vector3.Distance(agent.transform.position, hit.position) > 0.01f)
            {
                agent.Warp(hit.position);
                //Debug.Log($"Agent warped to valid NavMesh position: {hit.position}");
            }
            // Revert enabled state if it was disabled
            if (!wasEnabled)
            {
                agent.enabled = false;
            }
            return true;
        }
        else
        {
            // Try a fallback position if provided
            if (fallbackReference != null)
            {
                Vector3 fallbackPos = fallbackReference.position;
                if (NavMesh.SamplePosition(fallbackPos, out NavMeshHit fallbackHit, maxDistance * 2, NavMesh.AllAreas))
                {
                    agent.Warp(fallbackHit.position);
                    Debug.Log($"Agent warped to fallback NavMesh position near {fallbackReference.name}: {fallbackHit.position}");
                    if (!wasEnabled)
                    {
                        agent.enabled = false;
                    }
                    return true;
                }
            }

            Debug.LogError($"Could not find a valid NavMesh position for agent {agent.name}, even with fallback!");
            if (!wasEnabled)
            {
                agent.enabled = false;
            }
            return false;
        }
    }
}