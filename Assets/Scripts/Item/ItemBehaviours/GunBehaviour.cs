using UnityEngine;

public class GunBehaviour : ItemFunctionality
{
    private bool IsMagInGun = false;
    private int ammo = 1;
    public override void Execute(EquipmentSlot currentSlot)
    {
        //shoot a lil bit as long as ammo
    }
    
    public override void SpecialExecute(EquipmentSlot currentSlot)
    {
        //change firemode
    }

     public override bool DependantExecute(int value) 
     {
         if (IsMagInGun)
         {
             return false;
         }

         if (ammo > 0)
         {
             ammo = value + 1;
         }
         ammo = value;
         return true;
    }
}
