using UnityEngine;
using System.Collections;

public class MoveTo2 : MonoBehaviour
{
    public Transform goal;  // Exposed to the Inspector to manually assign a target
    UnityEngine.AI.NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

        // Check if NavMeshAgent component is attached
        if (agent == null)
        {
            Debug.LogError("NavMeshAgent component is missing from this game object.");
            return; // Exit early if the NavMeshAgent component is missing
        }

        // If no goal is manually assigned, try to find the "Player" object
        if (goal == null)
        {
            GameObject siPlayer = GameObject.Find("Player");

            if (siPlayer != null)
            {
                goal = siPlayer.transform; // Assign the found player as the goal
            }
            else
            {
                Debug.LogWarning("No 'Player' object found. Please assign a goal manually.");
            }
        }
    }

    void Update()
    {
        // Exit early if the NavMeshAgent component is missing
        if (agent == null)
        {
            return;
        }

        if (goal != null)
        {
            if (agent.isOnNavMesh)
            {
                agent.destination = goal.position; // Move towards the goal
            }
            else
            {
                Debug.LogError("Agent is not on NavMesh");
            }
        }
        else
        {
            Debug.LogWarning("No goal assigned to the agent.");
        }
    }
}
