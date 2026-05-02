using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    private float speed;
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float groundDrag = 5f;
    public float jumpForce = 5f;
    public float jumpCooldown = 0.25f;
    public float airMultiplier = 0.5f;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask whatIsGround;
    public LayerMask whatIsBuilding;

    [Header("References")]
    public Transform orientation;
    public Transform xrCamera;

    [Header("XR Input")]
    public XRNode moveHand = XRNode.LeftHand;
    public XRNode actionHand = XRNode.RightHand;

    [Tooltip("How far the thumbstick must move before it counts as movement.")]
    public float moveDeadzone = 0.15f;

    [Tooltip("Stick press used for sprint. Usually true for Quest thumbstick click.")]
    public bool useLeftStickClickForSprint = true;
    public bool useRightStickClickForSprint = true;

    [Tooltip("Use primary button (A on right / X on left) for jump.")]
    public bool usePrimaryButtonForJump = true;

    [Tooltip("Optional fallback: allow jump from action-hand stick click too.")]
    public bool useStickClickForJump = false;

    private bool grounded;
    private bool groundedBuilding;
    private bool readyToJump = true;

    private float horizontalInput;
    private float verticalInput;
    private bool sprintHeld;
    private bool jumpPressedThisFrame;

    private Vector3 moveDirection;
    private Rigidbody rb;

    public MovementState state;

    public enum MovementState
    {
        walking,
        sprinting,
        air,
        wallrunning,
        wallstick
    }

    public bool wallrunning;
    public bool wallstick;

    private bool lastPrimaryButtonState;
    private bool lastActionStickClickState;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("PlayerMovement requires a Rigidbody on the same GameObject.");
            enabled = false;
            return;
        }

        if (orientation == null)
        {
            orientation = transform;
        }

        if (xrCamera == null && Camera.main != null)
        {
            xrCamera = Camera.main.transform;
        }

        rb.freezeRotation = true;
        readyToJump = true;
    }

    private void Update()
    {
        UpdateGroundedState();
        ReadXRInput();
        HandleJump();
        SpeedControl();
        StateHandler();

        rb.linearDamping = (grounded || groundedBuilding) ? groundDrag : 0f;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void UpdateGroundedState()
    {
        float rayLength = playerHeight * 0.5f + 0.3f;

        grounded = Physics.Raycast(transform.position, Vector3.down, rayLength, whatIsGround);
        groundedBuilding = Physics.Raycast(transform.position, Vector3.down, rayLength, whatIsBuilding);
    }

    private void ReadXRInput()
    {
        horizontalInput = 0f;
        verticalInput = 0f;
        sprintHeld = false;
        jumpPressedThisFrame = false;

        InputDevice moveDevice = GetDevice(moveHand);
        InputDevice actionDevice = GetDevice(actionHand);

        // Movement from left thumbstick by default
        if (moveDevice.isValid &&
            moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 moveAxis))
        {
            if (moveAxis.magnitude >= moveDeadzone)
            {
                horizontalInput = moveAxis.x;
                verticalInput = moveAxis.y;
            }
        }

        // Sprint from stick click(s)
        bool leftStickClick = false;
        bool rightStickClick = false;

        if (moveHand == XRNode.LeftHand && moveDevice.isValid)
            moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out leftStickClick);

        if (moveHand == XRNode.RightHand && moveDevice.isValid)
            moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out rightStickClick);

        if (actionHand == XRNode.LeftHand && actionDevice.isValid)
            actionDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out leftStickClick);

        if (actionHand == XRNode.RightHand && actionDevice.isValid)
            actionDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out rightStickClick);

        if ((useLeftStickClickForSprint && leftStickClick) ||
            (useRightStickClickForSprint && rightStickClick))
        {
            sprintHeld = true;
        }

        // Jump from primary button (A/X) and optional stick-click fallback
        bool primaryButton = false;
        bool actionStickClick = false;

        if (actionDevice.isValid)
        {
            actionDevice.TryGetFeatureValue(CommonUsages.primaryButton, out primaryButton);
            actionDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out actionStickClick);
        }

        bool jumpRaw = false;

        if (usePrimaryButtonForJump && primaryButton)
            jumpRaw = true;

        if (useStickClickForJump && actionStickClick)
            jumpRaw = true;

        // Edge detect so jump only fires once per press
        jumpPressedThisFrame =
            (usePrimaryButtonForJump && primaryButton && !lastPrimaryButtonState) ||
            (useStickClickForJump && actionStickClick && !lastActionStickClickState);

        lastPrimaryButtonState = primaryButton;
        lastActionStickClickState = actionStickClick;
    }

    private void HandleJump()
    {
        if (jumpPressedThisFrame && readyToJump && (grounded || groundedBuilding))
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void StateHandler()
    {
        if (wallrunning)
        {
            state = MovementState.wallrunning;
            return;
        }

        if (wallstick)
        {
            state = MovementState.wallstick;
            return;
        }

        if ((grounded || groundedBuilding) && sprintHeld)
        {
            state = MovementState.sprinting;
            speed = sprintSpeed;
        }
        else if (grounded || groundedBuilding)
        {
            state = MovementState.walking;
            speed = walkSpeed;
        }
        else
        {
            state = MovementState.air;
            speed = walkSpeed;
        }
    }

    private void MovePlayer()
    {
        if (rb == null)
            return;

        if (xrCamera == null)
        {
            if (Camera.main != null)
                xrCamera = Camera.main.transform;
            else
                return;
        }

        Vector3 headForward = xrCamera.forward;
        headForward.y = 0f;
        headForward.Normalize();

        Vector3 headRight = xrCamera.right;
        headRight.y = 0f;
        headRight.Normalize();

        moveDirection = headForward * verticalInput + headRight * horizontalInput;

        if (moveDirection.sqrMagnitude <= 0.0001f)
            return;

        float moveForce = speed * 10f;

        if (grounded || groundedBuilding)
        {
            rb.AddForce(moveDirection.normalized * moveForce, ForceMode.Force);
        }
        else
        {
            rb.AddForce(moveDirection.normalized * moveForce * airMultiplier, ForceMode.Force);
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (flatVel.magnitude > speed)
        {
            Vector3 limitedVel = flatVel.normalized * speed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private InputDevice GetDevice(XRNode node)
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(node, devices);

        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i].isValid)
                return devices[i];
        }

        return default;
    }
}