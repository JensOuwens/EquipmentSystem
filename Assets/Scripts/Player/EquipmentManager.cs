using System.Collections;
using System.Net;
using Unity.Mathematics;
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

    private GameObject HandPointLeft;
    private GameObject HandPointRight;
    private GameObject HatPoint;

    public EquipmentManager(GameObject left, GameObject right, GameObject head)
    {
        HandPointLeft = left;
        HandPointRight = right;
        HatPoint = head;
    }

 private void AttachItem(EquippedItem item, GameObject handPoint)
    {
        if (item == null || item.prefab == null || handPoint == null)
            return;

        GameObject obj = item.prefab;
        
        Rigidbody rb = obj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Collider col = obj.GetComponent<Collider>();

        if (col != null)
            col.enabled = false;
        
        obj.transform.SetParent(handPoint.transform);
        
        obj.transform.localPosition = Vector3.zero;

        //im too lazy to actually fix the models
        if (obj.transform.name == "Flashlight")
        {
            obj.transform.localRotation = Quaternion.identity;
        }
        else
        {
            obj.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        }
    }

    private void DropItem(EquippedItem item)
    {
        if (item == null || item.prefab == null)
            return;

        GameObject obj = item.prefab;
        
        obj.transform.SetParent(null);
        
        Rigidbody rb = obj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        Collider col = obj.GetComponent<Collider>();

        if (col != null)
            col.enabled = true;
    }

    public void EquipItem(EquippedItem item, EquipmentSlot slot)
    {
        if (item == null)
            return;

        switch (slot)
        {
            case EquipmentSlot.Head:
                if (item.itemData.equipSlot == EquipmentSlot.Head ||
                    item.itemData.equipSlot == EquipmentSlot.All)
                {
                    if (CurrentHeadSlot != null)
                        DropItem(CurrentHeadSlot);

                    CurrentHeadSlot = item;
                    item.functionality.SetEquipmentManager(this);
                    AttachItem(item, HatPoint);
                }
                break;

            case EquipmentSlot.RightHand:
                if (item.itemData.equipSlot == EquipmentSlot.RightHand ||
                    item.itemData.equipSlot == EquipmentSlot.Hand ||
                    item.itemData.equipSlot == EquipmentSlot.All)
                {
                    if (CurrentRightHandSlot != null)
                        DropItem(CurrentRightHandSlot);

                    CurrentRightHandSlot = item;
                    item.functionality.SetEquipmentManager(this);
                    AttachItem(item, HandPointRight);
                }
                break;

            case EquipmentSlot.LeftHand:
                if (item.itemData.equipSlot == EquipmentSlot.LeftHand ||
                    item.itemData.equipSlot == EquipmentSlot.Hand ||
                    item.itemData.equipSlot == EquipmentSlot.All)
                {
                    if (CurrentLeftHandSlot != null)
                        DropItem(CurrentLeftHandSlot);

                    CurrentLeftHandSlot = item;
                    item.functionality.SetEquipmentManager(this);
                    AttachItem(item, HandPointLeft);
                }
                break;
        }
    }

    public void UnequipItem(EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Head:
                DropItem(CurrentHeadSlot);
                CurrentHeadSlot = null;
                break;

            case EquipmentSlot.RightHand:
                DropItem(CurrentRightHandSlot);
                CurrentRightHandSlot = null;
                break;

            case EquipmentSlot.LeftHand:
                DropItem(CurrentLeftHandSlot);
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

        equippedItem.functionality.Execute(slot);
    }
    
    
    public void StopUsingItem(EquipmentSlot slot)
    {
        EquippedItem equippedItem = GetEquippedItem(slot);

        if (equippedItem == null)
            return;

        if (equippedItem.functionality is GunBehaviour gun)
        {
            gun.StopFiring();
        }
    }



    public void SpecialAction()
    {
        if (CurrentLeftHandSlot != null &&
            CurrentLeftHandSlot.itemData.HasSpecialUse)
        {
            CurrentLeftHandSlot.functionality.SpecialExecute(EquipmentSlot.LeftHand);
        }
        else if (CurrentRightHandSlot != null &&
                 CurrentRightHandSlot.itemData.HasSpecialUse)
        {
            CurrentRightHandSlot.functionality.SpecialExecute(EquipmentSlot.RightHand);
        }
        else if (CurrentHeadSlot != null &&
                 CurrentHeadSlot.itemData.HasSpecialUse)
        {
            CurrentHeadSlot.functionality.SpecialExecute(EquipmentSlot.Head);
        }
    }
    
    public EquippedItem GetEquippedItem(EquipmentSlot slot)
    {
        return slot switch
        {
            EquipmentSlot.LeftHand => CurrentLeftHandSlot,
            EquipmentSlot.RightHand => CurrentRightHandSlot,
            EquipmentSlot.Head => CurrentHeadSlot,
            _ => null
        };
    }
    
    public EquippedItem GetOtherHandItem(EquipmentSlot currentHand)
    {
        return currentHand switch
        {
            EquipmentSlot.LeftHand => CurrentRightHandSlot,
            EquipmentSlot.RightHand => CurrentLeftHandSlot,
            _ => null
        };
    }
}
