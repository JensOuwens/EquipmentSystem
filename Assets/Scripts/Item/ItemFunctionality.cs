using UnityEngine;

/// <summary>
/// Base class for functionality
/// </summary>
public abstract class ItemFunctionality : MonoBehaviour
{
    public abstract void Execute();

    public virtual void SpecialExecute()
    {
        
    }
}
