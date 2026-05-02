using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// HudLiveFeed.cs
/// ─────────────────────────────────────────────────────────────────────────────
/// Drives HUD text dynamically:
/// • Timer (MM:SS)
/// • Remaining civilians (live count)
/// 
/// Clean, single-responsibility HUD updater.
/// </summary>
public class HudLiveFeed : MonoBehaviour
{
    [Header("Auto-found at Start if left empty")]
    public MissionManager missionManager;
    public PlayerCarryController carryController;

    [Header("Text targets (auto-found by name if left empty)")]
    public TMP_Text objectiveText;
    public TMP_Text timerText;

    private void Start()
    {
        // Get references safely
        if (missionManager == null)
            missionManager = MissionManager.Instance ?? Object.FindFirstObjectByType<MissionManager>();

        if (carryController == null)
            carryController = Object.FindFirstObjectByType<PlayerCarryController>();

        // Find Objective Text
        if (objectiveText == null)
        {
            Transform t = GameObject.Find("MissionHUD")?.transform.Find("ObjectiveText");
            if (t != null) objectiveText = t.GetComponent<TMP_Text>();
        }

        // Find Timer Text
        if (timerText == null)
        {
            Transform t = GameObject.Find("MissionHUD")?.transform.Find("TimerText");
            if (t != null) timerText = t.GetComponent<TMP_Text>();
        }
    }

    private void Update()
    {
        if (missionManager == null) return;
        if (PauseMenu.paused || missionManager.MissionEnded) return;

        int saved    = missionManager.CiviliansSaved;
        int mustSave = missionManager.CiviliansMustBeSaved;

        // ─────────────────────────────
        // TIMER
        // ─────────────────────────────
        if (timerText != null)
        {
            float t   = missionManager.TimeRemaining;
            int   min = Mathf.FloorToInt(t / 60f);
            int   sec = Mathf.FloorToInt(t % 60f);

            timerText.text = $"MISSION TIME  {min:00}:{sec:00}";

            // Flash red when time is low
            if (t <= 15f)
            {
                float pulse = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f));
                timerText.color = Color.Lerp(
                    new Color(0.90f, 0.25f, 0.22f, 1f),
                    new Color(1.00f, 0.88f, 0.40f, 1f),
                    pulse);
            }
            else
            {
                timerText.color = new Color(1.00f, 0.88f, 0.40f, 1f); // gold
            }
        }

        // ─────────────────────────────
        // REMAINING CIVILIANS (FIXED)
        // ─────────────────────────────
        if (objectiveText != null)
        {
            int left = Mathf.Max(0, mustSave - saved);

            if (left > 0)
            {
                objectiveText.text =
                    $"{left} civilian{(left == 1 ? "" : "s")} still need rescue";
            }
            else
            {
                objectiveText.text =
                    $"{mustSave} civilians rescued ✓";
            }
        }
    }
}