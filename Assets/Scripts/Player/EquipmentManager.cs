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

        // Disable physics while equipped
        Rigidbody rb = obj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Collider col = obj.GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        // Parent to hand point
        obj.transform.SetParent(handPoint.transform);

        // Reset local transform
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
    }

    private void DropItem(EquippedItem item)
    {
        if (item == null || item.prefab == null)
            return;

        GameObject obj = item.prefab;

        // Detach from player
        obj.transform.SetParent(null);

        // Restore physics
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

        equippedItem.functionality.Execute();
    }


    public void SpecialAction()
    {
        if (CurrentLeftHandSlot != null &&
            CurrentLeftHandSlot.itemData.HasSpecialUse)
        {
            CurrentLeftHandSlot.functionality.SpecialExecute();
        }
        else if (CurrentRightHandSlot != null &&
                 CurrentRightHandSlot.itemData.HasSpecialUse)
        {
            CurrentRightHandSlot.functionality.SpecialExecute();
        }
        else if (CurrentHeadSlot != null &&
                 CurrentHeadSlot.itemData.HasSpecialUse)
        {
            CurrentHeadSlot.functionality.SpecialExecute();
        }
    }

}
