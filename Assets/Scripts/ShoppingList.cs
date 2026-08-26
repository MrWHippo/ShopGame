using UnityEngine;
using System.Collections.Generic;

public class ShoppingList
{
    public List<Item> items = new List<Item>();

    public void AddItem(Item item)
    {
        items.Add(item);
    }

}