using System.Collections.Generic;
using UnityEngine;

public class PlayerCarryController : MonoBehaviour
{
    [Header("Carry")]
    [SerializeField] private Transform carryAnchor;
    [SerializeField] private int maxCarryCapacity = 10;
    [SerializeField] private Vector3 carryStartOffset = new Vector3(0f, 0.8f, -0.35f);
    [SerializeField] private Vector3 carryStepOffset = new Vector3(0f, 0.28f, -0.1f);

    private readonly List<RescueTarget> carriedTargets = new List<RescueTarget>();

    public int CarryingCount => carriedTargets.Count;
    public int MaxCarryCapacity => maxCarryCapacity;

    public bool CanCarryMore =>
        CarryingCount < MaxCarryCapacity &&
        (MissionManager.Instance == null || !MissionManager.Instance.MissionEnded);

    public Transform CarryAnchor => carryAnchor != null ? carryAnchor : transform;

    public bool TryCarry(RescueTarget target)
    {
        if (target == null || !CanCarryMore || carriedTargets.Contains(target))
            return false;

        carriedTargets.Add(target);
        target.BeginCarry(this, carriedTargets.Count - 1);
        return true;
    }

    public Vector3 GetCarryLocalOffset(int index)
    {
        return carryStartOffset + carryStepOffset * index;
    }

    public void DepositAll(SafeZoneTrigger safeZone)
    {
        if (safeZone == null || carriedTargets.Count == 0)
            return;

        RescueTarget[] toDeposit = carriedTargets.ToArray();
        carriedTargets.Clear();

        for (int i = 0; i < toDeposit.Length; i++)
        {
            if (toDeposit[i] != null)
                safeZone.Deposit(toDeposit[i]);
        }
    }

    public void DropAll()
    {
        RescueTarget[] toDrop = carriedTargets.ToArray();
        carriedTargets.Clear();

        foreach (RescueTarget target in toDrop)
        {
            if (target != null)
                target.ForceRelease();
        }
    }

    public void RemoveCarriedTarget(RescueTarget target)
    {
        if (target != null)
            carriedTargets.Remove(target);
    }
}