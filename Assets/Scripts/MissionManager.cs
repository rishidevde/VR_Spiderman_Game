using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [Header("Mission Settings")]
    [SerializeField] private float missionDurationSeconds = 60f;
    [SerializeField] private int civiliansToSave = 10;

    [Header("Actions")]
    [SerializeField] private bool freezeTimeOnMissionEnd = true;

    private float timeRemaining;
    private int civiliansSaved;
    private bool missionEnded;

    private PlayerCarryController carryController;
    private GameObject gameUIRoot;

    public bool MissionEnded => missionEnded;
    public float TimeRemaining => timeRemaining;
    public int CiviliansSaved => civiliansSaved;
    public int CiviliansMustBeSaved => civiliansToSave;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        timeRemaining = missionDurationSeconds;
        civiliansSaved = 0;
        missionEnded = false;

        ResolveReferences();
    }

    private void Start()
    {
        // Re-resolve after runtime UI/bootstrap has had a chance to build scene objects
        ResolveReferences();
    }

    private void Update()
    {
        if (missionEnded || PauseMenu.paused)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            LoseMission();
        }
    }

    private void ResolveReferences()
    {
        if (carryController == null)
            carryController = Object.FindFirstObjectByType<PlayerCarryController>();

        if (gameUIRoot == null)
            gameUIRoot = GameObject.Find("GameUI");

        if (gameUIRoot == null)
        {
            PauseMenu pm = Object.FindFirstObjectByType<PauseMenu>();
            if (pm != null)
                gameUIRoot = pm.gameUI;
        }
    }

    /// <summary>
    /// Called when civilians are deposited into the safe zone.
    /// </summary>
    public void RegisterDelivered(int count)
    {
        if (missionEnded)
            return;

        civiliansSaved += count;

        if (civiliansSaved >= civiliansToSave)
            WinMission();
    }

    /// <summary>
    /// Convenience alias for a single rescue.
    /// </summary>
    public void RegisterRescue()
    {
        RegisterDelivered(1);
    }

    private void WinMission()
    {
        if (missionEnded)
            return;

        missionEnded = true;
        EndMissionTimeHandling();

        if (carryController != null)
            carryController.DropAll();
    }

    private void LoseMission()
    {
        if (missionEnded)
            return;

        missionEnded = true;
        EndMissionTimeHandling();

        if (carryController != null)
            carryController.DropAll();
    }

    private void EndMissionTimeHandling()
    {
        // VR-only: no cursor state changes here

        if (freezeTimeOnMissionEnd)
            Time.timeScale = 0f;

        if (gameUIRoot != null)
            gameUIRoot.SetActive(false);
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}