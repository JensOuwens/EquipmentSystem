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

     [Header("Equipment Input")]
     [SerializeField] private LayerMask equipmentLayerMask;
     [SerializeField] private float equipRaycastDistance = 5f;

     private bool isWaitingForEquipmentSlot;
     private RaycastHit equipHit;
     
    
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

        useLeftAction = inputActionMap.FindAction("UseLeft");
        useLeftAction.performed += ctx =>
            equipmentManager.UseItem(EquipmentSlot.LeftHand);

        useRightAction = inputActionMap.FindAction("UseRight");
            useRightAction.performed += ctx =>
                equipmentManager.UseItem(EquipmentSlot.RightHand);
            
        //need to handle this still
        SpecialUseAction = inputActionMap.FindAction("SpecialUse");
        //SpecialUseAction.performed += ctx =>
            
        equipAction = inputActionMap.FindAction("EquipItem");
        equipAction.performed += ctx => CheckIfEquippable();
            
        //need unequip logic still
        unequipAction = inputActionMap.FindAction("UnequipItem");
        
        //need to check if right slot still
        leftHandAction = inputActionMap.FindAction("LefthandSlot");
        leftHandAction.performed += ctx =>
        {
            if (!isWaitingForEquipmentSlot) return;

            isWaitingForEquipmentSlot = false;
            
            equipmentManager.UnequipItem(EquipmentSlot.LeftHand);
            equipmentManager.EquipItem(equipHit.collider.gameObject.GetComponent<PickUpableItem>().PickUp(), EquipmentSlot.LeftHand);
        };

        
        rightHandAction = inputActionMap.FindAction("RightHandSlot");
        rightHandAction.performed += ctx =>
        {
            if (!isWaitingForEquipmentSlot) return;

            isWaitingForEquipmentSlot = false;

            equipmentManager.UnequipItem(EquipmentSlot.RightHand);
            equipmentManager.EquipItem(equipHit.collider.gameObject.GetComponent<PickUpableItem>().PickUp(), EquipmentSlot.RightHand);
        };
        
        headAction = inputActionMap.FindAction("HeadSlot");

        headAction.performed += ctx =>
        {
            if (!isWaitingForEquipmentSlot) return;

            isWaitingForEquipmentSlot = false;

            equipmentManager.UnequipItem(EquipmentSlot.Head);
            equipmentManager.EquipItem(equipHit.collider.gameObject.GetComponent<PickUpableItem>().PickUp(), EquipmentSlot.Head);
        };
        
        inputActionMap.Enable();
    }

    private void CheckIfEquippable()
    {
        
        if (isWaitingForEquipmentSlot)
        {
            isWaitingForEquipmentSlot = false;
            return;
        }
        
        
        Ray ray = Camera.main.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f)
        );

        if (Physics.Raycast(ray, out equipHit, equipRaycastDistance))
        {
            if ((equipmentLayerMask.value & (1 << equipHit.collider.gameObject.layer)) != 0)
            {
                isWaitingForEquipmentSlot = true;
            }
            else
            {
                isWaitingForEquipmentSlot = false;
            }
        }
        else
        {
            isWaitingForEquipmentSlot = false;
        }
    }
}
