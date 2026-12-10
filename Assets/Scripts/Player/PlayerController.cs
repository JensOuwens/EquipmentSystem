using UnityEngine;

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

    private float xRotation;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Move(Vector2 direction)
    {
        moveDirection = Vector2.ClampMagnitude(direction, 1f);
    }

    public void CameraMove(Vector2 direction)
    {
        lookDirection += direction;
    }

    private void Update()
    {
        RotateCamera();
        MovePlayer();
    }

    private void MovePlayer()
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 movement =
            forward * moveDirection.y +
            right * moveDirection.x;

        movement = Vector3.ClampMagnitude(movement, 1f);

        playerCharacterController.Move(
            movement * moveSpeed * Time.deltaTime
        );
    }

    private void RotateCamera()
    {
        float mouseX = lookDirection.x * mouseSensitivity;
        float mouseY = lookDirection.y * mouseSensitivity;
        
        lookDirection = Vector2.zero;
        
        transform.Rotate(Vector3.up * mouseX);
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);
    }
}