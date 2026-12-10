
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
    private InputActionMap inputActionMap;

    [Header("External References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CharacterController playerCharacterController;
    public EquipmentManager equipmentManager;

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

    private InputAction quitAction;

    [Header("Equipment Input")]
    [SerializeField] private LayerMask equipmentLayerMask;
    [SerializeField] private float equipRaycastDistance = 5f;

    private bool isWaitingForEquipmentSlot;
    private bool isWaitingForUnequipSlot;

    private RaycastHit equipHit;

    [Header("Equipment Points")]
    [SerializeField] private GameObject equipPointLeft;
    [SerializeField] private GameObject equipPointRight;
    [SerializeField] private GameObject equipPointHead;

    [SerializeField] private LayerMask InteractableLayermask;

    void Start()
    {
        equipmentManager = new EquipmentManager(
            equipPointLeft,
            equipPointRight,
            equipPointHead
        );

        inputActionMap = inputActionAsset.FindActionMap("Player");

        moveAction = inputActionMap.FindAction("Move");

        moveAction.performed += ctx =>
            playerController.Move(ctx.ReadValue<Vector2>());

        moveAction.canceled += ctx =>
            playerController.Move(Vector2.zero);


        lookAction = inputActionMap.FindAction("Look");

        lookAction.performed += ctx =>
            playerController.CameraMove(ctx.ReadValue<Vector2>());

        lookAction.canceled += ctx =>
            playerController.CameraMove(Vector2.zero);

        // USE ITEMS

        useLeftAction = inputActionMap.FindAction("UseLeft");

        useLeftAction.started += ctx =>
            equipmentManager.UseItem(EquipmentSlot.LeftHand);

        useLeftAction.canceled += ctx =>
            equipmentManager.StopUsingItem(EquipmentSlot.LeftHand);


        useRightAction = inputActionMap.FindAction("UseRight");

        useRightAction.started += ctx =>
            equipmentManager.UseItem(EquipmentSlot.RightHand);

        useRightAction.canceled += ctx =>
            equipmentManager.StopUsingItem(EquipmentSlot.RightHand);


        // SPECIAL ACTION
        SpecialUseAction = inputActionMap.FindAction("SpecialUse");
        SpecialUseAction.performed += ctx =>
            equipmentManager.SpecialAction();

        // EQUIP INPUT
        equipAction = inputActionMap.FindAction("EquipItem");
        equipAction.performed += ctx => CheckIfEquippable();

        // UNEQUIP INPUT
        unequipAction = inputActionMap.FindAction("UnequipItem");
        unequipAction.performed += ctx => StartUnequip();

        // SLOT INPUTS
        leftHandAction = inputActionMap.FindAction("LefthandSlot");
        leftHandAction.performed += ctx => HandleSlot(EquipmentSlot.LeftHand);

        rightHandAction = inputActionMap.FindAction("RightHandSlot");
        rightHandAction.performed += ctx => HandleSlot(EquipmentSlot.RightHand);

        headAction = inputActionMap.FindAction("HeadSlot");
        headAction.performed += ctx => HandleSlot(EquipmentSlot.Head);
        
        quitAction = inputActionMap.FindAction("Quit");
        quitAction.performed += ctx => Quit();

        inputActionMap.Enable();
    }

    private void CheckIfEquippable()
    {
        if (isWaitingForEquipmentSlot || isWaitingForUnequipSlot)
        {
            CancelSlotSelection();
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f)
        );

        if (Physics.Raycast(ray, out equipHit, equipRaycastDistance, equipmentLayerMask))
        {
            PickUpableItem pickup =
                equipHit.collider.GetComponentInParent<PickUpableItem>();

            if (pickup != null)
                isWaitingForEquipmentSlot = true;
        }
        else if (Physics.Raycast(ray, out RaycastHit hit, equipRaycastDistance, InteractableLayermask))
        {
            if (equipmentManager.GetEquippedItem(EquipmentSlot.LeftHand) != null &&  equipmentManager.GetEquippedItem(EquipmentSlot.RightHand) != null) return;
            
            hit.transform.gameObject.GetComponent<Interactable>().Execute();
        }
    }

    private void StartUnequip()
    {
        if (isWaitingForEquipmentSlot || isWaitingForUnequipSlot)
        {
            CancelSlotSelection();
            return;
        }

        isWaitingForUnequipSlot = true;
    }

    private void HandleSlot(EquipmentSlot slot)
    {
        if (isWaitingForEquipmentSlot)
        {
            isWaitingForEquipmentSlot = false;

            PickUpableItem pickup =
                equipHit.collider.GetComponentInParent<PickUpableItem>();

            if (pickup == null)
                return;

            equipmentManager.EquipItem(pickup.PickUp(), slot);
            return;
        }
        
        if (isWaitingForUnequipSlot)
        {
            isWaitingForUnequipSlot = false;
            equipmentManager.UnequipItem(slot);
        }
    }

    private void CancelSlotSelection()
    {
        isWaitingForEquipmentSlot = false;
        isWaitingForUnequipSlot = false;
    }

    private void Quit()
    {
        Application.Quit();
    }
}
