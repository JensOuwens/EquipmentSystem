using Unity.VisualScripting;
using UnityEngine;

public class FlashlightBehaviour : ItemFunctionality
{
    private bool IsFlashlightOn = false;
    [SerializeField] private Light flashlightPoint;
    
    public override void Execute()
    {
        IsFlashlightOn = !IsFlashlightOn;
        flashlightPoint.enabled = IsFlashlightOn;
    }
}
