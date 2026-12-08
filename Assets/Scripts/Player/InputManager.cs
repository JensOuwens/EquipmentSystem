using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// TODO: Add behaviours
/// </summary>
public class InputManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
     private InputActionMap inputActionMap;
     
     [Header("External References")]
     
     [SerializeField] private PlayerController playerController;
     [SerializeField] private CharacterController playerCharacterController;
     private EquipmentManager equipmentManager;
     
     private InputAction moveAction;
     private InputAction lookAction;
     
     private InputAction equipAction;
     private InputAction unequipAction;
     
     private InputAction leftHandAction;
     private InputAction rightHandAction;
     private InputAction headAction;
     
     private InputAction useLeftAction;
     private InputAction useRightAction;
     private InputAction SpecialUseAction;

     [SerializeField] private Item testitem;
     
    
    void Start()
    {
        equipmentManager = new EquipmentManager();
        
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

        useLeftAction = inputActionAsset.FindAction("UseLeft");
        useLeftAction.performed += ctx =>
            equipmentManager.UseItem(EquipmentSlot.LeftHand);

        useRightAction = inputActionAsset.FindAction("UseRight");
            useRightAction.performed += ctx =>
                equipmentManager.UseItem(EquipmentSlot.RightHand);
            
        SpecialUseAction = inputActionAsset.FindAction("SpecialUse");
        SpecialUseAction.performed += ctx =>
            
        equipAction = inputActionAsset.FindAction("EquipItem");
        
        unequipAction = inputActionAsset.FindAction("UnequipItem");
        
        leftHandAction = inputActionAsset.FindAction("LefthandSlot");
        
        rightHandAction = inputActionAsset.FindAction("RightHandSlot");
        
        headAction = inputActionAsset.FindAction("HeadSlot");
        
        //equipmentManager.EquipItem(testitem, EquipmentSlot.LeftHand);
    }

    private void SetCurrentItemTarget()
    {
        
    }
}
