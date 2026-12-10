using System;
using UnityEngine;
using UnityEngine.Events;

public class Button : Interactable
{
    [SerializeField] private UnityEvent onClick;
    [SerializeField] private AudioSource audioSource;
    public override void Execute()
    {
        audioSource.Play();
        onClick?.Invoke();
    }
}
