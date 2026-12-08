using UnityEngine;

/// <summary>
/// Scriptable object data class for equippable items
/// </summary>
[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/EquipmentItem", order = 1)]
public class Item : ScriptableObject
{
    public string itemName;
    public bool isInteractable;
    public bool isOtherItemDependant;
    public bool HasSpecialUse;
    public Item dependantItem;
    public EquipmentSlot equipSlot;
    public GameObject ItemPrefab;
    public Sprite ItemSprite;
}
