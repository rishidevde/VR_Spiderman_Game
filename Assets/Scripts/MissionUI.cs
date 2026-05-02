using UnityEngine;

/// <summary>
/// MissionUI.cs — DISABLED
/// 
/// All HUD updating (timer, civilians saved, carrying count, remaining)
/// is now handled by GameUISetup.Update() which polls MissionManager.Instance
/// directly every frame.
///
/// This component does nothing. It exists only so existing scene references
/// to MissionUI don't cause missing-script errors.
/// You can safely delete this file and remove the MissionUI GameObject
/// from your scene if you prefer a clean hierarchy.
/// </summary>
public class MissionUI : MonoBehaviour
{
    private void Awake()
    {
        // Disable self immediately — GameUISetup owns the HUD
        enabled = false;
    }
}