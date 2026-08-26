using UnityEngine;

public class Item
{
    public string itemName;
    public int itemID;
    public float price;

    public Item(string itemName, int itemID, float price)
    {
        this.itemName = itemName;
        this.itemID = itemID;
        this.price = price;
    }

    public string GetName()
    {
        return itemName;
    }
}