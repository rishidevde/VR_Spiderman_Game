using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using TMPro;

public class PlayerRescueInteractor : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private Transform interactionOrigin;
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private LayerMask rescueLayerMask = ~0;
    [SerializeField] private PlayerCarryController carryController;

    [Header("XR Input")]
    [SerializeField] private XRNode interactHand = XRNode.RightHand;
    [SerializeField] private bool usePrimaryButton = true;
    [SerializeField] private bool useTriggerButton = false;

    [Header("UI")]
    [SerializeField] private TMP_Text interactionText;

    private RescueTarget currentTarget;
    private bool lastPrimaryButtonState;
    private bool lastTriggerButtonState;

    private void Awake()
    {
        AutoResolveReferences();
    }

    private void Update()
    {
        AutoResolveReferences();

        if (MissionManager.Instance != null && MissionManager.Instance.MissionEnded)
        {
            currentTarget = null;
            SetInteractionText(string.Empty);
            return;
        }

        DetectTarget();

        if (currentTarget != null)
        {
            if (carryController != null && !carryController.CanCarryMore)
            {
                SetInteractionText("Carry full. Return to safe zone.");
            }
            else
            {
                SetInteractionText(currentTarget.PromptText);
            }

            if (WasInteractPressedThisFrame() && carryController != null)
            {
                currentTarget.TryPickup(carryController);
            }
        }
        else
        {
            SetInteractionText(string.Empty);
        }
    }

    public void AssignInteractionText(TMP_Text textComponent)
    {
        interactionText = textComponent;
    }

    private void AutoResolveReferences()
    {
        if (carryController == null)
        {
            carryController = GetComponentInParent<PlayerCarryController>();
            if (carryController == null)
                carryController = Object.FindFirstObjectByType<PlayerCarryController>();
        }

        if (interactionOrigin == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                interactionOrigin = mainCam.transform;
            }
            else
            {
                Camera childCamera = GetComponentInChildren<Camera>(true);
                if (childCamera != null)
                    interactionOrigin = childCamera.transform;
            }
        }
    }

    private void DetectTarget()
    {
        currentTarget = null;

        Transform origin = interactionOrigin != null ? interactionOrigin : transform;

        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, interactionDistance, rescueLayerMask))
        {
            currentTarget = hit.collider.GetComponentInParent<RescueTarget>();

            if (currentTarget != null && (currentTarget.IsRescued || currentTarget.IsCarried))
                currentTarget = null;
        }
    }

    private bool WasInteractPressedThisFrame()
    {
        InputDevice device = GetDevice(interactHand);

        bool primaryButton = false;
        bool triggerButton = false;

        if (device.isValid)
        {
            if (usePrimaryButton)
                device.TryGetFeatureValue(CommonUsages.primaryButton, out primaryButton);

            if (useTriggerButton)
                device.TryGetFeatureValue(CommonUsages.triggerButton, out triggerButton);
        }

        bool pressedThisFrame =
            (usePrimaryButton && primaryButton && !lastPrimaryButtonState) ||
            (useTriggerButton && triggerButton && !lastTriggerButtonState);

        lastPrimaryButtonState = primaryButton;
        lastTriggerButtonState = triggerButton;

        return pressedThisFrame;
    }

    private void SetInteractionText(string textValue)
    {
        if (interactionText != null)
            interactionText.text = textValue;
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