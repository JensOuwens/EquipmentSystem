using UnityEngine;

/// <summary>
/// Base class for functionality
/// </summary>
public abstract class ItemFunctionality : MonoBehaviour
{
    public abstract void Execute(EquipmentSlot currentSlot);

    public virtual void SpecialExecute(EquipmentSlot currentSlot)
    {
        
    }

    public virtual bool DependantExecute(int value)
    {
        return false;
    }
    
    protected EquipmentManager equipmentManager;

    public void SetEquipmentManager(EquipmentManager manager)
    {
        equipmentManager = manager;
    }
}
