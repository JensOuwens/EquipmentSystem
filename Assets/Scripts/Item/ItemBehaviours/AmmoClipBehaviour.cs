using UnityEngine;

public class AmmoClipBehaviour : ItemFunctionality
{
    [SerializeField] private int AmmoCounter = 0;
    private int MaxAmmo = 6;
    
    public override void Execute(EquipmentSlot currentSlot)
    {
        EquippedItem magazine = equipmentManager.GetEquippedItem(currentSlot);

        if (magazine == null) return;

        EquippedItem gun = equipmentManager.GetOtherHandItem(currentSlot);

        if (gun == null) return;
        
        if (gun.functionality.DependantExecute(AmmoCounter))
        {
            Destroy(equipmentManager.GetEquippedItem(currentSlot).prefab);
            equipmentManager.UnequipItem(currentSlot);
        }

    }

    public override bool DependantExecute(int value)
    {
        if (AmmoCounter >= MaxAmmo)
        {
            return false;
        }
        AmmoCounter++;
        return true;
    }
}
