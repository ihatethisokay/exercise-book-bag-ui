using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingInterface:
MonoBehaviour
{
    public static CraftingInterface Instance;

    public Image ItemIcon;
    public Image MaterialsIcon_1;
    public Image MaterialsIcon_2;
    public Image MaterialsIcon_3;
    public TMP_Text ItemName;
    public TMP_Text Materials_1;
    public TMP_Text Materials_2;
    public TMP_Text Materials_3;

    private void Awake()
    {
        Instance =this;
    }
    public void ShowItem
    (
        Sprite itemicon,
        Sprite materialsicon_1,
        Sprite materialsicon_2,
        Sprite materialsicon_3,
        string itemname,
        string materials_1,
        string materials_2,
        string materials_3
    )
    {
    ItemIcon.sprite = itemicon;
    MaterialsIcon_1.sprite = materialsicon_1;
    MaterialsIcon_2.sprite = materialsicon_2;
    MaterialsIcon_3.sprite = materialsicon_3;
    ItemName.text = itemname;
    Materials_1.text = materials_1;
    Materials_2.text = materials_2;
    Materials_3.text = materials_3;

    }
}
