using UnityEngine;

[System.Serializable]
public class EquippedItem
{
    public Item itemData;
    public ItemFunctionality functionality;
    public GameObject prefab;

    public EquippedItem(Item item, ItemFunctionality functionality, GameObject prefab)
    {
        this.itemData = item;
        this.functionality = functionality;
        this.prefab = prefab;
    }
}
