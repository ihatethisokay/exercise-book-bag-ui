using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryDetailUI :
MonoBehaviour
{
    public static InventoryDetailUI Instance;

    public Image itemIcon;
    public TMP_Text itemName;
    public TMP_Text itemType;
    public TMP_Text itemQuantity;
    public TMP_Text itemDescription;

    private void Awake()
    {
        Instance = this;
    }
    public void ShowItem
     (
        Sprite icon,
        string name,
        string type,
        int quantity,
        string description
     )
    {
        itemIcon.sprite  = icon ;
        itemName.text = name;
        itemType.text = type ;
        itemQuantity.text = "×" + quantity;
        itemDescription.text = description;
    }
}
