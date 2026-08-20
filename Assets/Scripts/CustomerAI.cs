using UnityEngine;
using UnityEngine.AI;

public class CustomerAI : MonoBehaviour
{
    private NavMeshAgent agent;
    public int currentWalkPointIndex = 0;

    public Transform[] walkPoints;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GoToNextPoint();
    }

    private void Update()
    {
        if (!agent.pathPending && agent.remainingDistance <=  agent.stoppingDistance)
        {
            GoToNextPoint();
        }
    }

    private void GoToNextPoint()
    {
        if (walkPoints.Length == 0)
            return;

        agent.SetDestination(walkPoints[currentWalkPointIndex].position);
        currentWalkPointIndex = (currentWalkPointIndex + 1) % walkPoints.Length;
    }
}
