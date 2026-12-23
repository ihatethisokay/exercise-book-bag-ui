using UnityEngine;
using UnityEngine.UI;

public class InventorySlot :
MonoBehaviour
{
    public Sprite icon;
    public string itemName;
    public string itemType;
    public int quantity;
    [TextArea]
    public string description;
    private Button button;
    private void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(OnSlotClicked); 
    }
    private void OnSlotClicked()
    {
        InventoryDetailUI.Instance.ShowItem
        (
            icon,
            itemName,
            itemType,
            quantity,
            description
        );
    }
}
