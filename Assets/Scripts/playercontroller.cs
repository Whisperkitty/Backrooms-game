using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]

public class playercontroller : MonoBehaviour
{

    [SerializeField] private InputActionAsset inputActions;

    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float runningSpeed = 9.0f;
    [SerializeField] private float crouchSpeed = 2.5f;

    [SerializeField] private float jumpForce = 8.0f;
    [SerializeField] private float gravity = 20.0f;

    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float lookAngleLimit = 90f;

    private Camera mainCamera;
    private CharacterController characterController;

    private InputAction moveInput;
    private InputAction runInput;
    
    private InputAction jumpInput;
    private bool jumped = false;

    private InputAction crouchInput;
    private float characterHeight;
    private float bottomY;

    private float currentMoveSpeed = 0.0f;
    private Vector3 moveDirection = Vector3.zero;
    private float lookAngle = 0.0f;



    void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();
        characterHeight = characterController.height;
        bottomY = characterController.center.y - (characterHeight * 0.5f);

        
        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Sprint");

        crouchInput = InputSystem.actions.FindAction("Crouch");
        crouchInput.started += Crouched;
        crouchInput.canceled += unCrouched;



        jumpInput = InputSystem.actions.FindAction("Jump");
        jumpInput.started += Jumped;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMoveSpeed = walkSpeed;
        
    }

    private void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

        if (!characterController.isGrounded)
            jumped = false;

        changeMoveSpeed();

        HandleMovement(moveVector);
        HandleLooking(mouseDelta);
    }

    private void OnDisable()
    {
        if (crouchInput != null) 
        {
            crouchInput.started -= Crouched;
            crouchInput.canceled -= unCrouched;
        }


        if (jumpInput != null)
            jumpInput.started -= Jumped;
    }


    private void changeMoveSpeed()
    {   
        if (crouchInput.IsPressed()) currentMoveSpeed = crouchSpeed;
        else if (runInput.IsPressed()) currentMoveSpeed = runningSpeed;
        else currentMoveSpeed = walkSpeed;
    }

    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = (jumped && characterController.isGrounded) ? jumpForce : oldY;

        if (!characterController.isGrounded)
            moveDirection.y -= gravity * Time.deltaTime;

        characterController.Move(moveDirection * Time.deltaTime);
    }

    private void Jumped(InputAction.CallbackContext _) { jumped = true; }

    private void Crouched(InputAction.CallbackContext _) { Crouching(true); }
    private void unCrouched(InputAction.CallbackContext _) { Crouching(false); }

    private void HandleLooking(Vector2 mouseDelta)
    {
        lookAngle += -mouseDelta.y * lookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle, -lookAngleLimit, lookAngleLimit);

        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * lookSensitivity, 0);
    }

    private void Crouching(bool isCrouched)
    {
        float oldHeight = characterController.height;
        float newHeight = isCrouched ? characterHeight * 0.5f : characterHeight;

        characterController.height = newHeight;
        characterController.center = new Vector3(characterController.center.x, bottomY + (newHeight * 0.5f), characterController.center.z);

        Transform capsuleTransform = transform.Find("Capsule");
        if (capsuleTransform != null)
        {
            Vector3 scale = capsuleTransform.localScale;
            scale.y = isCrouched ? 0.5f : 1f;
            capsuleTransform.localScale = scale;

            float capsuleHeight = 2f * capsuleTransform.localScale.y;
            Vector3 pos = capsuleTransform.localPosition;
            pos.y = bottomY + (capsuleHeight * 0.5f);
            capsuleTransform.localPosition = pos;
        } 

        if (mainCamera != null)
        {
            Vector3 camPos = mainCamera.transform.localPosition;
            camPos.y -= oldHeight - newHeight;
            mainCamera.transform.localPosition = camPos;
        }
    }
}
