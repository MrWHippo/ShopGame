using UnityEngine;
using TMPro;

public class StoreStatus : MonoBehaviour
{
    
    private string storeStatus;

    public TextMeshProUGUI balanceTextComponent;

    void Start()
    {
        storeStatus = "Open";
        UpdateStatusText();
    }

    private void UpdateStatusText()
    {
        balanceTextComponent.text = storeStatus;
    }

    public void CloseStore()
    {
        storeStatus = "Closed";
        UpdateStatusText();
    }

    public void OpenStore()
    {
        storeStatus = "Open";
        UpdateStatusText();
    }
}