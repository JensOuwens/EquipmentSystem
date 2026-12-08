using System.Net;
using UnityEngine;

/// <summary>
/// Handle equipping, unequipping and using of items
/// </summary>
[System.Serializable]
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
                if (item.equipSlot == EquipmentSlot.Head || item.equipSlot == EquipmentSlot.All)
                {
                    CurrentHeadSlot = item;   
                }
                break;
            case EquipmentSlot.RightHand:
                if (item.equipSlot == EquipmentSlot.RightHand || item.equipSlot == EquipmentSlot.Hand ||
                    item.equipSlot == EquipmentSlot.All)
                {
                    CurrentRightHandSlot = item;
                }
                break;
            case EquipmentSlot.LeftHand:
                if (item.equipSlot == EquipmentSlot.LeftHand || item.equipSlot == EquipmentSlot.Hand ||
                    item.equipSlot == EquipmentSlot.All)
                {
                    CurrentLeftHandSlot = item;
                }
                break;   
        }
    }

    public void UnequipItem(Item item)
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
                if (!CurrentHeadSlot.isInteractable) return;

                if (CurrentHeadSlot.isOtherItemDependant)
                {
                    if (CurrentHeadSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentHeadSlot.functionality.Execute();
                    }
                    else if (CurrentLeftHandSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentHeadSlot.functionality.Execute();
                    }
                    else if (CurrentRightHandSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentHeadSlot.functionality.Execute();
                    }
                }
                else
                {
                    CurrentHeadSlot.functionality.Execute();
                }
                break; 
            case EquipmentSlot.LeftHand:
                if (!CurrentLeftHandSlot.isInteractable) return;
                
                if (CurrentLeftHandSlot.isOtherItemDependant)
                {
                    if (CurrentHeadSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentLeftHandSlot.functionality.Execute();
                    }
                    else if (CurrentLeftHandSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentLeftHandSlot.functionality.Execute();
                    }
                    else if (CurrentRightHandSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentLeftHandSlot.functionality.Execute();
                    }
                }
                else
                {
                    CurrentLeftHandSlot.functionality.Execute();
                }
                break;
            case EquipmentSlot.RightHand:
                if (!CurrentRightHandSlot.isInteractable) return;
                
                if (CurrentRightHandSlot.isOtherItemDependant)
                {
                    if (CurrentHeadSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentRightHandSlot.functionality.Execute();
                    }
                    else if (CurrentLeftHandSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentRightHandSlot.functionality.Execute();
                    }
                    else if (CurrentRightHandSlot == CurrentHeadSlot.dependantItem)
                    {
                        CurrentRightHandSlot.functionality.Execute();
                    }
                }
                else
                {
                    CurrentRightHandSlot.functionality.Execute();
                }
                break;
        }
    }

    public void SpecialAction()
    {
        if (CurrentLeftHandSlot.HasSpecialUse)
        {
            CurrentLeftHandSlot.functionality.SpecialExecute();
        }
        else if (CurrentRightHandSlot.HasSpecialUse)
        {
            CurrentRightHandSlot.functionality.SpecialExecute();
        }
        else if (CurrentHeadSlot.HasSpecialUse)
        {
            CurrentHeadSlot.functionality.SpecialExecute();
        }
    }
}
