using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BulletBehaviour : ItemFunctionality
{
    public override void Execute(EquipmentSlot currentSlot)
    {
        EquippedItem bullet = equipmentManager.GetEquippedItem(currentSlot);

        if (bullet == null) return;

        EquippedItem magazine = equipmentManager.GetOtherHandItem(currentSlot);

        if (magazine == null) return;
        
        if (magazine.functionality.DependantExecute(0))
        {
            Destroy(equipmentManager.GetEquippedItem(currentSlot).prefab);
            equipmentManager.UnequipItem(currentSlot);
        }
        
    }
}
