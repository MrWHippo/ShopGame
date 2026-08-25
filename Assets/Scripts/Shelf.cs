using UnityEngine;
using System.Collections.Generic;

public class Shelf : MonoBehaviour
{
    public int shelfID;
    public Transform viewpoint;

    public Dictionary<Item, int> itemsOnShelf = new Dictionary<Item, int>();

    public void Start()
    {
        ShopManager shopManager = FindObjectOfType<ShopManager>();
        if (shopManager != null)
        {
            shopManager.AddShelf(this);
        }
        else
        {
            Debug.LogError("ShopManager not found in the scene.");
        }
    }

    public int GetShelfId()
    {
        return shelfID;
    }

    public void addItem(Item item, int quantity)
    {
        if (itemsOnShelf.ContainsKey(item))
        {
            itemsOnShelf[item] += quantity;
        }
        else
        {
            itemsOnShelf[item] = quantity;
        }
    }
}
