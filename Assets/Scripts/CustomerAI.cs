using UnityEngine;
using UnityEngine.AI;

public class CustomerAI : MonoBehaviour
{
    private ShopManager shopManager;
    private NavMeshAgent agent;
    public ShoppingList shoppingList;
    public int currentWalkPointIndex = 0;

    public Transform[] walkPoints;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GenerateWalkPoints();

        GoToNextPoint();
    }

    private void GenerateWalkPoints()
    {
        if (shoppingList != null)
        {
            walkPoints = new Transform[shoppingList.items.Count];

            for (int i = 0; i < shoppingList.items.Count; i++)
            {
                Item item = shoppingList.items[i];
                Shelf shelf = shopManager.GetShelfFor(item.itemName);
                walkPoints[i] = shelf.viewpoint;
            }
        } else
        {
            Debug.LogError("Customer has no shopping list.");
        }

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

        if (currentWalkPointIndex == walkPoints.Length - 1)
        {
            Debug.Log("Customer has completed their shopping list.");
            // Here you can add logic to handle what happens when the customer finishes their shopping.
        }
        else
        {
            currentWalkPointIndex++;
        }
    }
}
