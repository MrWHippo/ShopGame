using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPlacer : MonoBehaviour
{
    [Header("Placement Settings")]
    [SerializeField] private Placeable itemPrefab;
    [SerializeField] public Transform playerCamera;
    [SerializeField] private float maxPlacementDistance = 10f;
    [SerializeField] private LayerMask placementLayerMask;

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) // Left mouse button
        {
            if (!TryPlaceItem())
            {
                //
            }
        }
    }

    private bool TryPlaceItem()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxPlacementDistance))
        {   

            if ((placementLayerMask.value & (1 << hit.collider.gameObject.layer)) == 0)
            {
                Debug.Log("Cannot place item here. Ray collided with a layer non-placeable layer.");
                return false; // The hit object is not in the placement layer mask
            }

            Vector3 directionToPlayer = playerCamera.position - hit.point;

            directionToPlayer.y = 0; // remove vertical component to keep the item upright

            Quaternion facingRotation = Quaternion.LookRotation(directionToPlayer) * Quaternion.Euler(0, -90, 0); // Rotate so item faces player

            Placeable spawnedItem = Instantiate(itemPrefab, hit.point, facingRotation);

            spawnedItem.name = $"{itemPrefab.name}_id{spawnedItem.GetId()}";
            return true;
        }
        Debug.Log("Cannot place item here. Distance too far");
        return false;
    }
}
