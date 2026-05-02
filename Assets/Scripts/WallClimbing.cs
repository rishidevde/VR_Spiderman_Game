using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class WallClimbing : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Rigidbody rb;
    public LayerMask whatIsWall;
    public FirstPerson cam;

    [Header("XR Input")]
    public XRNode moveHand = XRNode.LeftHand;
    public float climbInputThreshold = 0.5f;

    [Header("Climbing")]
    public float climbSpeed = 4f;
    public bool climbing;

    [Header("Detection")]
    public float detectionLength = 1f;
    public float sphereCastRadius = 0.3f;
    public float maxWallLookAngle = 60f;

    private float wallLookAngle;
    private RaycastHit frontWallHit;
    private bool wallFront;
    private float verticalInput;

    private void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (orientation == null)
        {
            PlayerMovement movement = GetComponent<PlayerMovement>();
            orientation = movement != null && movement.orientation != null ? movement.orientation : transform;
        }

        if (cam == null)
        {
            cam = GetComponentInChildren<FirstPerson>(true);
            if (cam == null)
                cam = Object.FindFirstObjectByType<FirstPerson>();
        }
    }

    private void Update()
    {
        if (orientation == null || rb == null)
            return;

        ReadXRInput();
        WallCheck();
        StateMachine();
    }

    private void FixedUpdate()
    {
        if (climbing)
            Climbing();
    }

    private void ReadXRInput()
    {
        verticalInput = 0f;

        InputDevice device = GetDevice(moveHand);
        if (device.isValid &&
            device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
        {
            verticalInput = axis.y;
        }
    }

    private void StateMachine()
    {
        bool wantsToClimb = verticalInput > climbInputThreshold;

        if (wallFront && wantsToClimb && wallLookAngle < maxWallLookAngle)
        {
            if (!climbing)
                StartClimbing();
        }
        else
        {
            if (climbing)
                StopClimbing();
        }
    }

    private void WallCheck()
    {
        wallFront = Physics.SphereCast(
            transform.position,
            sphereCastRadius,
            orientation.forward,
            out frontWallHit,
            detectionLength,
            whatIsWall
        );

        if (wallFront)
            wallLookAngle = Vector3.Angle(orientation.forward, -frontWallHit.normal);
        else
            wallLookAngle = 999f;
    }

    private void StartClimbing()
    {
        climbing = true;

        if (cam != null)
            cam.DoFov(90f);
    }

    private void Climbing()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = climbSpeed;
        rb.linearVelocity = velocity;

        rb.useGravity = false;
    }

    private void StopClimbing()
    {
        climbing = false;
        rb.useGravity = true;

        if (cam != null)
            cam.DoFov(80f);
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