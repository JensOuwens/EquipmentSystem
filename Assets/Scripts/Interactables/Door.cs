using System;
using UnityEngine;

public class Door : Interactable
{
    [SerializeField] private bool isLocked = true;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip doorOpen;
    [SerializeField] private AudioClip doorUnlock;
    private bool isOpen = false;

    public override void Execute()
    {
        if (isLocked) return;
        
        audioSource.clip = doorOpen;
        audioSource.Play();

        if (isOpen)
        {
            this.gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            isOpen = false;
        }
        else
        {
            this.gameObject.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            isOpen = true;
        }
    }

    public bool UnlockDoor()
    {
        if (!isLocked) return false;
        isLocked = !isLocked;
        return true;
    }
    
    public void PlayKeyNoise()
    {
        audioSource.clip = doorUnlock;
        audioSource.Play();
    }
}
