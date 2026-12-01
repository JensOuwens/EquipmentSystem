using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
     private InputActionMap inputActionMap;
     
     [Header("External References")]
     
     [SerializeField] private PlayerController playerController;
     [SerializeField] private CharacterController playerCharacterController;
     
     private InputAction moveAction;
     private InputAction lookAction;
    
    void Start()
    {
        inputActionMap = inputActionAsset.FindActionMap("Player");
        
        moveAction =  inputActionMap.FindAction("Move");
        moveAction.performed += ctx =>
            playerController.Move(ctx.ReadValue<Vector2>());
        moveAction.canceled += ctx =>
            playerController.Move(Vector2.zero);
        
        lookAction = inputActionMap.FindAction("Look");
        lookAction.performed += ctx => 
            playerController.CameraMove(ctx.ReadValue<Vector2>());
        lookAction.canceled += ctx =>
            playerController.CameraMove(Vector2.zero);
    }
}
