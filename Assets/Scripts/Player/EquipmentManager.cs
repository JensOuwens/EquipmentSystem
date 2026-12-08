using System.Net;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Handle equipping, unequipping and using of items
/// </summary>
[System.Serializable]
public class EquipmentManager
{
    private EquippedItem CurrentLeftHandSlot;
    private EquippedItem CurrentRightHandSlot;
    private EquippedItem CurrentHeadSlot;

    public void EquipItem(EquippedItem item, EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Head:
                if (item.itemData.equipSlot == EquipmentSlot.Head || item.itemData.equipSlot == EquipmentSlot.All)
                {
                    CurrentHeadSlot = item;   
                }
                break;
            case EquipmentSlot.RightHand:
                if (item.itemData.equipSlot == EquipmentSlot.RightHand || item.itemData.equipSlot == EquipmentSlot.Hand ||
                    item.itemData.equipSlot == EquipmentSlot.All)
                {
                    CurrentRightHandSlot = item;
                }
                break;
            case EquipmentSlot.LeftHand:
                if (item.itemData.equipSlot == EquipmentSlot.LeftHand || item.itemData.equipSlot == EquipmentSlot.Hand ||
                    item.itemData.equipSlot == EquipmentSlot.All)
                {
                    CurrentLeftHandSlot = item;
                }
                break;   
        }
    }

    public void UnequipItem(EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Head:
                CurrentHeadSlot = null;
                break;
            case EquipmentSlot.RightHand:
                CurrentRightHandSlot = null;
                break;
            case EquipmentSlot.LeftHand:
                CurrentLeftHandSlot = null;
                break;
        }   
    }
    
    public void UseItem(EquipmentSlot slot)
    {
        EquippedItem equippedItem = slot switch
        {
            EquipmentSlot.LeftHand => CurrentLeftHandSlot,
            EquipmentSlot.RightHand => CurrentRightHandSlot,
            EquipmentSlot.Head => CurrentHeadSlot,
            _ => null
        };

        if (equippedItem == null)
            return;

        if (!equippedItem.itemData.isInteractable)
            return;

        equippedItem.functionality.Execute();
    }

    public void SpecialAction()
    {
        if (CurrentLeftHandSlot.itemData.HasSpecialUse)
        {
            CurrentLeftHandSlot.functionality.SpecialExecute();
        }
        else if (CurrentRightHandSlot.itemData.HasSpecialUse)
        {
            CurrentRightHandSlot.functionality.SpecialExecute();
        }
        else if (CurrentHeadSlot.itemData.HasSpecialUse)
        {
            CurrentHeadSlot.functionality.SpecialExecute();
        }
    }
}
