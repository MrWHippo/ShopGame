using UnityEngine;
using System.Collections.Generic;

public class Shelf : Placeable
{
    [SerializeField] private ShopManager shopManager;

    [SerializeField] private Dictionary<Item, int> itemsOnShelf = new Dictionary<Item, int>();

    public void Awake()
    {
        shopManager = FindObjectOfType<ShopManager>();

        if (shopManager != null)
        {
            id = shopManager.GetNextAvailableShelfId(); // change later to do smth about an invalid id
            shopManager.AddShelf(this);

            // temp
            addItem(new Item("Apple", 1, 0.5f ), 10);
        }
        else
        {
            Debug.LogError("ShopManager not found in the scene.");
        }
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
            shopManager.UpdateStock(item.itemName, id);
        }
    }
}
