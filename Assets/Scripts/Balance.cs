using UnityEngine;
using TMPro;

public class Balance : MonoBehaviour
{
    
    public float money;
    //public GameObject balanceText;

    public TextMeshProUGUI balanceTextComponent;

    void Start()
    {
        money = 100f;
        UpdateBalanceText();
    }

    private void UpdateBalanceText()
    {
        balanceTextComponent.text = "£ " + money.ToString("F2");
    }

    public void Add(float value)
    {
        money += value;
        UpdateBalanceText();
    }

    public bool Subtract(float value)
    {
        if (money >= value)
        {
            money -= value;
            UpdateBalanceText();
            return true;
        }
        else
        {
            Debug.Log("Not enough money to subtract " + value);
            return false;
        }
    }

    public float GetBalance()
    {
        return money;
    }
}
