using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterController playerCharacterController;
    [SerializeField] private Transform playerCamera;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 12f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 0.1f;

    private Vector2 moveDirection;
    private Vector2 lookDirection;

    private float xRotation = 0f;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    //update movement direction
    public void Move(Vector2 direction)
    {
        moveDirection = direction;
    }

    //update camera direction
    public void CameraMove(Vector2 direction)
    {
        lookDirection = direction;
    }

    private void Update()
    {
        MovePlayer();
        RotateCamera();
    }

    //grab input direction and move player depending on look direction
    private void MovePlayer()
    {
        Vector3 forward = playerCamera.forward;
        Vector3 right = playerCamera.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement =
            forward * moveDirection.y +
            right * moveDirection.x;

        movement = Vector3.ClampMagnitude(movement, 1f);

        playerCharacterController.Move(
            movement * (moveSpeed * Time.deltaTime)
        );
    }

    //takes input direction and moves the camera according to it
    private void RotateCamera()
    {
        float mouseX = lookDirection.x * mouseSensitivity;
        float mouseY = lookDirection.y * mouseSensitivity;
        
        transform.Rotate(Vector3.up * mouseX);
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}