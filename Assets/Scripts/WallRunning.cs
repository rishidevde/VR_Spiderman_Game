using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class WallRunning : MonoBehaviour
{
    [Header("Wallrunning")]
    public LayerMask whatIsWall;
    public LayerMask whatIsGround;
    public float wallRunForce = 20f;
    public float wallClimbSpeed = 3f;
    public float wallJumpUpForce = 8f;
    public float wallJumpSideForce = 5f;

    [Header("XR Input")]
    public XRNode moveHand = XRNode.LeftHand;
    public XRNode actionHand = XRNode.RightHand;
    public float inputThreshold = 0.2f;
    public float verticalRunThreshold = 0.5f;

    [Header("Detection")]
    public float wallCheckDistance = 0.8f;
    public float minJumpHeight = 1.5f;

    private RaycastHit leftWallhit;
    private RaycastHit rightWallhit;
    private RaycastHit forwardWallhit;
    private RaycastHit backWallhit;

    private bool wallLeft;
    private bool wallRight;
    private bool wallForward;
    private bool wallBack;

    [Header("References")]
    public Transform orientation;
    public FirstPerson cam;
    public WallClimbing wc;

    private PlayerMovement pm;
    private Rigidbody rb;

    private bool upwardsRunning;
    private bool downwardsRunning;
    private float horizontalInput;
    private float verticalInput;
    private bool jumpPressedThisFrame;
    private bool lastJumpButtonState;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();

        if (orientation == null)
            orientation = pm != null && pm.orientation != null ? pm.orientation : transform;

        if (wc == null)
            wc = GetComponent<WallClimbing>();

        if (cam == null)
        {
            cam = GetComponentInChildren<FirstPerson>(true);
            if (cam == null)
                cam = Object.FindFirstObjectByType<FirstPerson>();
        }
    }

    private void Update()
    {
        if (rb == null || pm == null || orientation == null)
            return;

        ReadXRInput();
        CheckForWall();
        StateMachine();
    }

    private void FixedUpdate()
    {
        if (pm.wallrunning)
            WallRunningMovement();

        if (pm.wallstick)
            WallStick();
    }

    private void ReadXRInput()
    {
        horizontalInput = 0f;
        verticalInput = 0f;
        upwardsRunning = false;
        downwardsRunning = false;
        jumpPressedThisFrame = false;

        InputDevice moveDevice = GetDevice(moveHand);
        InputDevice actionDevice = GetDevice(actionHand);

        if (moveDevice.isValid &&
            moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
        {
            horizontalInput = axis.x;
            verticalInput = axis.y;
        }

        bool stickClick = false;
        if (moveDevice.isValid)
            moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out stickClick);

        upwardsRunning = stickClick && verticalInput > verticalRunThreshold;
        downwardsRunning = stickClick && verticalInput < -verticalRunThreshold;

        bool jumpButton = false;
        if (actionDevice.isValid)
            actionDevice.TryGetFeatureValue(CommonUsages.primaryButton, out jumpButton);

        jumpPressedThisFrame = jumpButton && !lastJumpButtonState;
        lastJumpButtonState = jumpButton;
    }

    private void CheckForWall()
    {
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallhit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallhit, wallCheckDistance, whatIsWall);
        wallForward = Physics.Raycast(transform.position, orientation.forward, out forwardWallhit, wallCheckDistance, whatIsWall);
        wallBack = Physics.Raycast(transform.position, -orientation.forward, out backWallhit, wallCheckDistance, whatIsWall);
    }

    private bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
    }

    private void StateMachine()
    {
        bool movingForwardOnStick = verticalInput > inputThreshold;
        bool nearAnyWall = wallLeft || wallRight || wallBack || wallForward;

        if ((wallLeft || wallRight) && movingForwardOnStick && AboveGround())
        {
            if (!pm.wallrunning)
            {
                StartWallRun();
                StopWallStick();
            }

            if (jumpPressedThisFrame)
                WallJump();
        }
        else if (nearAnyWall && !pm.wallrunning && AboveGround() && (wc == null || !wc.climbing))
        {
            if (!pm.wallstick)
                StartWallStick();
        }
        else
        {
            if (pm.wallrunning)
            {
                StopWallRun();
                rb.useGravity = true;
            }
            else if (pm.wallstick)
            {
                StopWallStick();
                rb.useGravity = true;
            }
        }
    }

    private void StartWallRun()
    {
        pm.wallrunning = true;

        if (cam != null)
            cam.DoFov(90f);

        if (cam != null && wallLeft)
            cam.DoTilt(-5f);

        if (cam != null && wallRight)
            cam.DoTilt(5f);
    }

    private void StartWallStick()
    {
        pm.wallstick = true;
    }

    private void WallRunningMovement()
    {
        rb.useGravity = false;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        Vector3 wallNormal = wallRight ? rightWallhit.normal : leftWallhit.normal;
        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        if ((orientation.forward - wallForward).magnitude > (orientation.forward + wallForward).magnitude)
            wallForward = -wallForward;

        rb.AddForce(wallForward * wallRunForce, ForceMode.Force);

        if (upwardsRunning)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, wallClimbSpeed, rb.linearVelocity.z);

        if (downwardsRunning)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -wallClimbSpeed, rb.linearVelocity.z);

        if (!(wallLeft && horizontalInput > inputThreshold) &&
            !(wallRight && horizontalInput < -inputThreshold))
        {
            rb.AddForce(-wallNormal * 100f, ForceMode.Force);
        }
    }

    private void WallStick()
    {
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
    }

    private void WallJump()
    {
        Vector3 wallNormal = wallRight ? rightWallhit.normal : leftWallhit.normal;
        Vector3 force = transform.up * wallJumpUpForce + wallNormal * wallJumpSideForce;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(force, ForceMode.Impulse);
    }

    private void StopWallRun()
    {
        pm.wallrunning = false;

        if (cam != null)
        {
            cam.DoFov(80f);
            cam.DoTilt(0f);
        }
    }

    private void StopWallStick()
    {
        pm.wallstick = false;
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