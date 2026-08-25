using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    public Shelf[] shelves = new Shelf[64];
    public Dictionary<string, int[]> stock = new Dictionary<string, int[]>();

    public Shelf GetShelfFor(string itemName)
    {
        return shelves[stock[itemName][0]]; // returns the first shelf for the item - later change logic
    }

    public void AddShelf(Shelf shelf)
    {
        if (shelves[shelf.GetShelfId()] != null)
        {
            Debug.LogError("Shelf with ID " + shelf.GetShelfId() + " already exists.");
            return;
        }

        shelves[shelf.GetShelfId()] = shelf;
    }

    public int GetNextAvailableShelfId()
    {
        for (int i = 0; i < shelves.Length; i++)
        {
            if (shelves[i] == null)
            {
                return i;
            }
        }

        Debug.LogError("Max Number of Shelves reached.");
        return -1;
    }

    public void UpdateStock(string itemName, int shelfId)
    {
        if (!stock.ContainsKey(itemName))
        {
            stock[itemName] = new int[] { shelfId };
        } 
        else {
            int[] shelfIds = stock[itemName];
            int[] newShelfIds = new int[shelfIds.Length + 1];

            System.Array.Copy(shelfIds, newShelfIds, shelfIds.Length);
            newShelfIds[shelfIds.Length] = shelfId;

            stock[itemName] = newShelfIds;
        }
    }
}