using UnityEngine;
using UnityEngine.UI;

public class RecipeSlot:
MonoBehaviour
{
    public Sprite itemicon;
    public Sprite materialsicon_1;
    public Sprite materialsicon_2;
    public Sprite materialsicon_3;
    public string itemname;
    public string materials_1;
    public string materials_2;
    public string materials_3;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnSlotClicked);
    }
    private void OnSlotClicked()
    {
        CraftingInterface.Instance.ShowItem
        (
            itemicon,
            materialsicon_1,
            materialsicon_2,
            materialsicon_3,
            itemname,
            materials_1,
            materials_2,
            materials_3
        );
    }
}
