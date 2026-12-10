using System;
using UnityEngine;
using UnityEngine.Events;

public class Button : Interactable
{
    [SerializeField] private UnityEvent onClick;
    public override void Execute()
    {
        //play noise
        onClick?.Invoke();
    }
}
