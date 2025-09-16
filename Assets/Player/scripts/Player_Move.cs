using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Move : MonoBehaviour
{
    [Header("Base setup")]
    public float walkingSpeed = 7.5f;
    public float runningSpeed = 11.5f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public float lookSpeed = 2.0f;
    public float lookXLimit = 45.0f;

    [Header("Dash Settings")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.3f;
    public float dashCooldown = 1.5f;
    public KeyCode dashKey = KeyCode.E;

    [Header("Weapon")]
    [SerializeField] private Transform weaponTransform;

    [Header("Camera Offsets")]
    [SerializeField] private float cameraYOffset = 0.4f;
    [SerializeField] private float cameraZOffset = -0.2f;

    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;

    [HideInInspector]
    public bool canMove = true;

    private Camera playerCamera;
    private Alteruna.Avatar _avatar;
    private Vector3 cameraLocalPosition;

    // Variables para el dash
    private bool isDashing = false;
    private float dashTimeRemaining = 0f;
    private float dashCooldownRemaining = 0f;
    private Vector3 dashDirection = Vector3.zero;

    void Start()
    {
        _avatar = GetComponent<Alteruna.Avatar>();

        if (!_avatar.IsMe)
            return;

        characterController = GetComponent<CharacterController>();
        playerCamera = Camera.main;

        if (playerCamera != null)
        {
            playerCamera.transform.SetParent(transform);
            playerCamera.transform.localPosition = new Vector3(0, cameraYOffset, cameraZOffset);
            cameraLocalPosition = playerCamera.transform.localPosition;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!_avatar.IsMe)
            return;

        HandleDashCooldown();
        HandleDash();

        if (!isDashing)
        {
            HandleNormalMovement();
        }

        HandleCameraRotation();
    }

    void HandleNormalMovement()
    {
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float curSpeedX = canMove ? (isRunning ? runningSpeed : walkingSpeed) * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? (isRunning ? runningSpeed : walkingSpeed) * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        HandleJumping(movementDirectionY);
        ApplyGravity();

        characterController.Move(moveDirection * Time.deltaTime);
    }

    void HandleJumping(float movementDirectionY)
    {
        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpSpeed;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }
    }

    void ApplyGravity()
    {
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }
    }

    void HandleCameraRotation()
    {
        if (canMove && playerCamera != null)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

            playerCamera.transform.localPosition = cameraLocalPosition;
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

            if (weaponTransform != null)
            {
                weaponTransform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            }

            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }
    }

    void HandleDash()
    {
        if (isDashing)
        {
            dashTimeRemaining -= Time.deltaTime;

            characterController.Move(dashDirection * dashSpeed * Time.deltaTime);

            moveDirection.y -= gravity * Time.deltaTime * 0.5f;

            if (dashTimeRemaining <= 0)
            {
                isDashing = false;
            }
        }
        else if (Input.GetKeyDown(dashKey) && canMove && dashCooldownRemaining <= 0)
        {
            StartDash();
        }
    }

    void HandleDashCooldown()
    {
        if (dashCooldownRemaining > 0)
        {
            dashCooldownRemaining -= Time.deltaTime;
        }
    }

    void StartDash()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        if (Mathf.Approximately(horizontalInput, 0) && Mathf.Approximately(verticalInput, 0))
        {
            dashDirection = transform.forward;
        }
        else
        {
            dashDirection = (transform.forward * verticalInput + transform.right * horizontalInput).normalized;
        }

        isDashing = true;
        dashTimeRemaining = dashDuration;
        dashCooldownRemaining = dashCooldown;

        if (!characterController.isGrounded)
        {
            moveDirection.y *= 0.5f;
        }

        Debug.Log("Dash iniciado en dirección: " + dashDirection);
    }
    public bool IsDashing()
    {
        return isDashing;
    }

    public float GetDashCooldownPercentage()
    {
        return 1f - (dashCooldownRemaining / dashCooldown);
    }
}