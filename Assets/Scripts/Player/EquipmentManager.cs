using UnityEngine;

/// <summary>
/// TODO: Check if item is allowed to enter slot, or if its interactable or dependant
/// </summary>
public class EquipmentManager
{
    private Item CurrentLeftHandSlot;
    private Item CurrentRightHandSlot;
    private Item CurrentHeadSlot;

    public void EquipItem(Item item, EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Head:
                CurrentHeadSlot = item;
                break;
            case EquipmentSlot.RightHand:
                CurrentRightHandSlot = item;
                break;
            case EquipmentSlot.LeftHand:
                CurrentLeftHandSlot = item;
                break;
        }
    }

    public void UnEquipItem(Item item)
    {
        if (CurrentHeadSlot == item)
        {
            CurrentHeadSlot = null;
        }
        else if (CurrentLeftHandSlot == item)
        {
            CurrentLeftHandSlot = null;
        }
        else if (CurrentRightHandSlot == item)
        {
            CurrentRightHandSlot = null;
        }
    }
    
    public void UseItem(EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Head:
                CurrentHeadSlot.functionality.Execute();
                break;
            case EquipmentSlot.LeftHand:
                CurrentLeftHandSlot.functionality.Execute();
                break;
            case EquipmentSlot.RightHand:
                CurrentRightHandSlot.functionality.Execute();
                break;
        }
    }
}
