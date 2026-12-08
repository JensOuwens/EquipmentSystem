using UnityEngine;

public class PickUpableItem : MonoBehaviour
{
    [SerializeField] private ItemFunctionality functionality;
    [SerializeField] private Item thisItem;
    
    public EquippedItem PickUp()
    {
        return new EquippedItem(thisItem, functionality, this.gameObject);
    }
}
