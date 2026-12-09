using Unity.VisualScripting;
using UnityEngine;

public class FlashlightBehaviour : ItemFunctionality
{
    private bool IsFlashlightOn = true;
    [SerializeField] private Light flashlightPoint;
    
    public override void Execute(EquipmentSlot currentSlot)
    {
        IsFlashlightOn = !IsFlashlightOn;
        flashlightPoint.enabled = IsFlashlightOn;
    }
}
