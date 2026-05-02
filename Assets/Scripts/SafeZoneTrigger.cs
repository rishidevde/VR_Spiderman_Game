using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SafeZoneTrigger : MonoBehaviour
{
    [Header("Safe Zone")]
    [SerializeField] private Transform safeZoneRoot;
    [SerializeField] private Transform slotOrigin;
    [SerializeField] private Vector3   slotSpacing = new Vector3(1.2f, 0f, 1.2f);
    [SerializeField] private int       columns     = 5;

    [Header("Optional Visual Feedback")]
    [SerializeField] private Renderer zoneRenderer;          // assign a plane/quad to tint on entry
    [SerializeField] private Color    idleColor    = new Color(0.2f, 0.8f, 0.3f, 0.25f);
    [SerializeField] private Color    activeColor  = new Color(0.2f, 1.0f, 0.4f, 0.55f);

    private int depositedCount;

    public Transform SafeZoneRoot => safeZoneRoot != null ? safeZoneRoot : transform;

    // ── Setup ─────────────────────────────────────────────────────────────────

    private void Awake()
    {
        Collider zoneCollider = GetComponent<Collider>();
        if (zoneCollider != null)
            zoneCollider.isTrigger = true;

        SetZoneColor(idleColor);
    }

    private void Reset()
    {
        Collider zoneCollider = GetComponent<Collider>();
        if (zoneCollider != null)
            zoneCollider.isTrigger = true;
    }

    // ── Trigger detection ─────────────────────────────────────────────────────

    private void OnTriggerEnter(Collider other)
    {
        PlayerCarryController carryController = FindCarryController(other);
        if (carryController == null || carryController.CarryingCount == 0)
            return;

        SetZoneColor(activeColor);
        carryController.DepositAll(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (FindCarryController(other) != null)
            SetZoneColor(idleColor);
    }

    // Search on the collider's GameObject AND up the parent chain
    private PlayerCarryController FindCarryController(Collider other)
    {
        PlayerCarryController cc = other.GetComponent<PlayerCarryController>();
        if (cc == null)
            cc = other.GetComponentInParent<PlayerCarryController>();
        return cc;
    }

    // ── Deposit a single civilian ─────────────────────────────────────────────

    public void Deposit(RescueTarget target)
    {
        if (target == null)
            return;

        target.DepositToSafeZone(this, depositedCount);
        depositedCount++;
    }

    // ── Position helpers ──────────────────────────────────────────────────────

    public Vector3 GetDepositWorldPosition(int index)
    {
        Transform origin = slotOrigin != null ? slotOrigin : SafeZoneRoot;
        int col = index % Mathf.Max(1, columns);
        int row = index / Mathf.Max(1, columns);
        Vector3 localOffset = new Vector3(slotSpacing.x * col, 0f, slotSpacing.z * row);
        return origin.TransformPoint(localOffset);
    }

    public Quaternion GetDepositRotation()
    {
        Transform origin = slotOrigin != null ? slotOrigin : SafeZoneRoot;
        return origin.rotation;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void SetZoneColor(Color color)
    {
        if (zoneRenderer != null)
            zoneRenderer.material.color = color;
    }

    // Call this if you ever reset the scene without reloading
    public void ResetDepositCount()
    {
        depositedCount = 0;
    }
}