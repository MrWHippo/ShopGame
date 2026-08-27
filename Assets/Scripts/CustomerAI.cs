using UnityEngine;
using UnityEngine.AI;

public class CustomerAI : MonoBehaviour
{
    private ShopManager shopManager;
    private NavMeshAgent agent;
    public ShoppingList shoppingList;
    public int nextWalkPointIndex = 0;

    public Transform[] walkPoints;

    private bool hasFinishedShopping = false;
    private bool hasPaid = false;
    private bool exitReached = false;

    private void Start()
    {   
        agent = GetComponent<NavMeshAgent>();

        shopManager = FindObjectOfType<ShopManager>();
        if (shopManager == null)
        {
            Debug.LogError("ShopManager not found in the scene.");
            return;
        }

        // temp
        shoppingList = new ShoppingList();
        shoppingList.AddItem(new Item("Apple", 1, 0.5f ));


        GenerateWalkPoints();

        GoToNextPoint();
    }

    private void GenerateWalkPoints()
    {
        if (shoppingList != null)
        {

            Debug.Log("Generating walk points for the customer's shopping list.");

            walkPoints = new Transform[shoppingList.items.Count + 1]; // +1 for the checkout point

            for (int i = 0; i < shoppingList.items.Count; i++)
            {
                Item item = shoppingList.items[i];
                if (item != null)
                {
                    Shelf shelf = shopManager.GetShelfFor(item.GetName());

                    Debug.Log("Walk point for " + item.GetName() + ": " + shelf.GetViewpoint().position);

                    if (shelf == null)
                    {
                        Debug.LogError("No shelf found for item: " + item.itemName);
                    } else
                    {
                        walkPoints[i] = shelf.GetViewpoint();
                    }
                }
                else
                {
                    Debug.LogError("Item in shopping list is null at index: " + i);
                }
            }

            walkPoints[shoppingList.items.Count] = GameObject.Find("CheckoutPoint").transform;

        } else
        {
            Debug.LogError("Customer has no shopping list.");
        }

    }

    private void Update()
    {
        if (!agent.pathPending && agent.remainingDistance <=  agent.stoppingDistance)
        {   
            if (exitReached)
            {
                Debug.Log("Customer has exited the store.");
                Destroy(gameObject); // Remove the customer from the scene
                return;
            }

            if (hasFinishedShopping)
            {
                hasPaid = true;
                Debug.Log("Customer has paid and is leaving the store.");
                agent.SetDestination(GameObject.Find("Exit").transform.position);
                exitReached = true;

            } else
            {
                // Customer has reached its destination - can add a wait time later
                GoToNextPoint();
            }
        }
    }

    private void GoToNextPoint()
    {
        if (walkPoints.Length == 0)
            return;

        agent.SetDestination(walkPoints[nextWalkPointIndex].position);

        if (nextWalkPointIndex == walkPoints.Length - 1)
        {
            Debug.Log("Customer has completed their shopping list.");
            hasFinishedShopping = true;
        }
        else
        {
            nextWalkPointIndex++;
        }
    }
}
