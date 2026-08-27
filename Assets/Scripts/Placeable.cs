using UnityEngine;

public class Placeable : MonoBehaviour
{
    [SerializeField] protected int id;
    [SerializeField] protected Transform viewpoint;

    public int GetId()
    {
        return id;
    }

    public Transform GetViewpoint()
    {
        return viewpoint;
    }
}