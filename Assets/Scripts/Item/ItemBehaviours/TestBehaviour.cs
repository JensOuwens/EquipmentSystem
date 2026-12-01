using UnityEngine;

/// <summary>
/// Test item Functionality
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Behaviours/TestBehaviour")]
public class TestBehaviour : ItemFunctionality
{
    public override void Execute()
    {
        Debug.Log("Test");
    }
}