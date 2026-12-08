using UnityEngine;

/// <summary>
/// Base class for functionality
/// </summary>
public abstract class ItemFunctionality : ScriptableObject
{
    public abstract void Execute();

    public virtual void SpecialExecute()
    {
        
    }
}
