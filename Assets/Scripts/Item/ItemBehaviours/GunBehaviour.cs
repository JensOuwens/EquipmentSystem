using UnityEngine;

public class GunBehaviour : ItemFunctionality
{
    private bool isMagInGun = false;
    private int ammo = 0;
    private bool isFullyAutomatic = false;

    private bool isTriggerHeld = false;

    [SerializeField] private float semiFireRate = 0.5f;
    [SerializeField] private float autoFireRate = 0.2f;
    [SerializeField] private GameObject BulletHoleDecalPrefab;
    private float nextFireTime = 0f;
    
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip dryFire;
    [SerializeField] private AudioClip shot;
    [SerializeField] private AudioClip magInsert;

    public override void Execute(EquipmentSlot currentSlot)
    {
        if (isFullyAutomatic)
        {
            isTriggerHeld = true;
            
            HandleShot();
        }
        else
        {
            HandleShot();
        }
    }

    private void Update()
    {
        if (isFullyAutomatic && isTriggerHeld)
        {
            HandleShot();
        }
    }

    private void HandleShot()
    {
        if (Time.time < nextFireTime)
            return;

        if (ammo <= 0)
        {
            //play click noise
            audioSource.clip = dryFire;
            audioSource.Play();

            SetFireRate();
            return;
        }
        
        ammo--;
        
        audioSource.clip = shot;
        audioSource.Play();
        
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit))
        {
            Quaternion decalRotation = Quaternion.LookRotation(-hit.normal);
            Vector3 decalPosition = hit.point + hit.normal * 0.01f;

            Instantiate(
                BulletHoleDecalPrefab,
                decalPosition,
                decalRotation
            );
        }

        SetFireRate();
    }

    private void SetFireRate()
    {
        float currentFireRate = isFullyAutomatic
            ? autoFireRate
            : semiFireRate;

        nextFireTime = Time.time + currentFireRate;
    }

    public void StopFiring()
    {
        isTriggerHeld = false;
    }

    public override void SpecialExecute(EquipmentSlot currentSlot)
    {
        isFullyAutomatic = !isFullyAutomatic;
        isTriggerHeld = false;
    }

    public override bool DependantExecute(int value)
    {
        if (isMagInGun)
            return false;

        audioSource.clip = magInsert;
        audioSource.Play();
        ammo = value;
        return true;
    }
}