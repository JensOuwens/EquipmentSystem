using UnityEngine;

public class KeyBehaviour : ItemFunctionality
{
    [SerializeField] private LayerMask doorLayerMask;
    [SerializeField] private AudioSource audioSource;
    public override void Execute(EquipmentSlot currentSlot)
    {
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit, 5, doorLayerMask))
        {
            if (hit.transform.gameObject.GetComponent<Door>().UnlockDoor())
            {
                hit.transform.gameObject.GetComponent<Door>().PlayKeyNoise();
                Destroy(equipmentManager.GetEquippedItem(currentSlot).prefab);
                equipmentManager.UnequipItem(currentSlot);   
            }
        }
    }
}
