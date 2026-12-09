using UnityEngine;

public class RockBehaviour : ItemFunctionality
{
    public override void Execute(EquipmentSlot currentSlot)
    {
        EquippedItem rock = equipmentManager.GetEquippedItem(currentSlot);
        

        if (rock == null) return;

        Rigidbody rb = rock.prefab.GetComponent<Rigidbody>();

        if (rb == null) return;
        

        equipmentManager.UnequipItem(currentSlot);
        

        rb.AddForce(
            Camera.main.transform.forward * 7f,
            ForceMode.Impulse
        );
    }
}
