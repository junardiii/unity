using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveTo : MonoBehaviour
{
    public Transform goal;  // Exposed to the Inspector to manually assign a target
    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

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
        if (agent == null)
        {
            return; // Exit early if the NavMeshAgent component is missing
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
