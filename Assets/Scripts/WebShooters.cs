using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class WebShooters : MonoBehaviour
{
    [Header("References")]
    public LayerMask whatIsWall;
    public FirstPerson cam;
    public Transform rightController;
    public Transform wrist;
    public Transform cameraTransform;
    public Transform player;

    [Header("XR Input")]
    public XRNode swingHand = XRNode.RightHand;
    public float triggerThreshold = 0.1f;

    [Header("Swing Settings")]
    public float maxDistance = 50f;
    public bool paused;

    private LineRenderer lr;
    private Vector3 webswingPoint;
    private SpringJoint joint;
    private bool wasSwinging;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        if (lr == null)
        {
            lr = gameObject.AddComponent<LineRenderer>();
            lr.widthMultiplier = 0.03f;
            lr.positionCount = 0;
        }

        if (player == null)
            player = transform;

        if (cameraTransform == null && cam != null)
            cameraTransform = cam.transform;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform == null)
        {
            Camera childCam = GetComponentInChildren<Camera>(true);
            if (childCam != null)
                cameraTransform = childCam.transform;
        }

        if (cam == null && cameraTransform != null)
        {
            cam = cameraTransform.GetComponent<FirstPerson>();
            if (cam == null)
                cam = cameraTransform.GetComponentInParent<FirstPerson>();
        }

        if (rightController == null)
            rightController = wrist;
    }

    private void Update()
    {
        bool isSwinging = ReadSwingInput();

        if (isSwinging && !wasSwinging)
            StartSwinging();
        else if (!isSwinging && wasSwinging)
            StopSwinging();

        wasSwinging = isSwinging;
    }

    private void LateUpdate()
    {
        ShootWeb();
    }

    private bool ReadSwingInput()
    {
        InputDevice device = GetDevice(swingHand);
        if (!device.isValid)
            return false;

        if (device.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
            return triggerValue > triggerThreshold;

        if (device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed))
            return triggerPressed;

        return false;
    }

    private void StartSwinging()
    {
        if (player == null)
            return;

        if (rightController == null)
            rightController = wrist;

        if (rightController == null && cameraTransform == null)
            return;

        Vector3 rayOrigin = rightController != null ? rightController.position : cameraTransform.position;
        Vector3 rayDirection = rightController != null ? rightController.forward : cameraTransform.forward;

        if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, maxDistance, whatIsWall))
        {
            webswingPoint = hit.point;

            if (joint != null)
                Destroy(joint);

            joint = player.gameObject.AddComponent<SpringJoint>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = webswingPoint;

            float distanceFromPoint = Vector3.Distance(player.position, webswingPoint);

            joint.maxDistance = distanceFromPoint * 0.8f;
            joint.minDistance = distanceFromPoint * 0.25f;
            joint.spring = 10f;
            joint.damper = 7f;
            joint.massScale = 1f;

            lr.positionCount = 2;

            if (cam != null)
                cam.DoFov(100f);
        }
    }

    private void StopSwinging()
    {
        lr.positionCount = 0;

        if (joint != null)
            Destroy(joint);

        if (cam != null)
        {
            cam.DoFov(80f);
            cam.DoTilt(0f);
        }
    }

    private void ShootWeb()
    {
        if (joint == null || paused)
            return;

        if (wrist == null)
            wrist = transform;

        lr.SetPosition(0, wrist.position);
        lr.SetPosition(1, webswingPoint);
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