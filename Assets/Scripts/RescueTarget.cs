using UnityEngine;

public class RescueTarget : MonoBehaviour
{
    [Header("Rescue")]
    [SerializeField] private string promptText = "Press A to pick up";

    private Rigidbody targetRigidbody;
    private Collider[] targetColliders;
    private Animator[] targetAnimators;
    private PlayerCarryController currentCarrier;
    private bool rescued;
    private bool carried;

    public bool IsRescued => rescued;
    public bool IsCarried => carried;
    public string PromptText => promptText;

    private void Awake()
    {
        targetRigidbody = GetComponent<Rigidbody>();
        targetColliders = GetComponentsInChildren<Collider>(true);
        targetAnimators = GetComponentsInChildren<Animator>(true);
    }

    public bool TryPickup(PlayerCarryController carrier)
    {
        if (carrier == null || rescued || carried || MissionManager.Instance == null || MissionManager.Instance.MissionEnded)
            return false;

        if (!carrier.TryCarry(this))
            return false;

        return true;
    }

    public void BeginCarry(PlayerCarryController carrier, int carryIndex)
    {
        currentCarrier = carrier;
        carried = true;
        rescued = false;

        if (targetRigidbody != null)
        {
            targetRigidbody.linearVelocity = Vector3.zero;
            targetRigidbody.angularVelocity = Vector3.zero;
            targetRigidbody.isKinematic = true;
            targetRigidbody.detectCollisions = false;
        }

        SetCollidersEnabled(false);
        SetAnimatorsEnabled(false);

        Transform carryAnchor = carrier.CarryAnchor;
        transform.SetParent(carryAnchor, false);
        transform.localPosition = carrier.GetCarryLocalOffset(carryIndex);
        transform.localRotation = Quaternion.identity;
    }

    public void DepositToSafeZone(SafeZoneTrigger safeZone, int depositIndex)
    {
        currentCarrier = null;
        carried = false;
        rescued = true;

        Transform parent = safeZone.SafeZoneRoot;
        transform.SetParent(parent, true);
        transform.position = safeZone.GetDepositWorldPosition(depositIndex);
        transform.rotation = safeZone.GetDepositRotation();

        if (targetRigidbody != null)
        {
            targetRigidbody.linearVelocity = Vector3.zero;
            targetRigidbody.angularVelocity = Vector3.zero;
            targetRigidbody.isKinematic = true;
            targetRigidbody.detectCollisions = false;
        }

        SetCollidersEnabled(false);
        SetAnimatorsEnabled(false);

        if (MissionManager.Instance != null)
            MissionManager.Instance.RegisterDelivered(1);
    }

    public void ForceRelease()
    {
        currentCarrier = null;
        carried = false;

        if (targetRigidbody != null)
        {
            targetRigidbody.isKinematic = false;
            targetRigidbody.detectCollisions = true;
        }

        SetCollidersEnabled(true);
        SetAnimatorsEnabled(true);
        transform.SetParent(null, true);
    }

    private void SetCollidersEnabled(bool enabled)
    {
        if (targetColliders == null)
            return;

        for (int i = 0; i < targetColliders.Length; i++)
        {
            if (targetColliders[i] != null)
                targetColliders[i].enabled = enabled;
        }
    }

    private void SetAnimatorsEnabled(bool enabled)
    {
        if (targetAnimators == null)
            return;

        for (int i = 0; i < targetAnimators.Length; i++)
        {
            if (targetAnimators[i] != null)
                targetAnimators[i].enabled = enabled;
        }
    }
}