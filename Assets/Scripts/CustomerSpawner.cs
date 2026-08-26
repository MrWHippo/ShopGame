using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject customerPrefab;

    public Transform customerSpawnPoint;

    void Start()
    {
        SpawnCustomer();
    }

    void SpawnCustomer()
    {
        Instantiate(customerPrefab, customerSpawnPoint.position, customerSpawnPoint.rotation);
    }
}