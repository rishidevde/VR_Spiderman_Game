using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// GameUISetup.cs
/// Attach this MonoBehaviour to one empty GameObject in every scene.
/// It auto-builds the runtime UI:
/// Scene 0   -> Main Menu
/// Scene 1+  -> HUD + Pause Menu + Options + Mission End Panels
///
/// VR-only version:
/// - Uses InputSystemUIInputModule instead of StandaloneInputModule
/// - Removes mouse sensitivity UI
/// - Replaces desktop control hints with VR control hints
/// - Keeps the existing bridge helpers for mission-end and interaction text wiring
/// </summary>
public class GameUISetup : MonoBehaviour
{
    [Header("Optional – drag existing objects to skip auto-creation")]
    public Canvas targetCanvas;
    public PauseMenu pauseMenuScript;
    public MissionManager missionManagerScript;
    public FirstPerson firstPersonScript;
    public Volume volumeScript;

    // Stored button refs for direct wiring
    private Button btnResume;
    private Button btnOptions;
    private Button btnMainMenu;
    private Button btnQuitPause;
    private Button btnBack;

    private Canvas canvas;
    private GameObject mainMenuPanel;
    private GameObject gameUIRoot;
    private GameObject pauseMenuPanel;
    private GameObject optionsPanel;
    private GameObject winPanel;
    private GameObject losePanel;
    private TMP_Text objectiveText;
    private TMP_Text timerText;
    private TMP_Text remainingText;
    private Slider volumeSlider;

    private PlayerCarryController cachedCarryController;

    // Palette
    private static readonly Color ColBg        = new Color(0.04f, 0.07f, 0.11f, 0.97f);
    private static readonly Color ColPanel     = new Color(0.06f, 0.09f, 0.14f, 0.93f);
    private static readonly Color ColPanelDark = new Color(0.03f, 0.05f, 0.09f, 0.97f);
    private static readonly Color ColBtn       = new Color(0.15f, 0.24f, 0.36f, 0.95f);
    private static readonly Color ColBtnHover  = new Color(0.22f, 0.35f, 0.50f, 1.00f);
    private static readonly Color ColAccent    = new Color(1.00f, 0.88f, 0.40f, 1.00f);
    private static readonly Color ColAccent2   = new Color(0.40f, 0.80f, 1.00f, 1.00f);
    private static readonly Color ColDanger    = new Color(0.90f, 0.25f, 0.22f, 1.00f);
    private static readonly Color ColSuccess   = new Color(0.20f, 0.85f, 0.45f, 1.00f);
    private static readonly Color ColText      = new Color(0.95f, 0.95f, 0.95f, 1.00f);
    private static readonly Color ColTextDim   = new Color(0.65f, 0.70f, 0.78f, 1.00f);

    private void Awake()
    {
        EnsureEventSystem();
        BuildCanvas();
        ClearOldCanvasChildren();

        int scene = SceneManager.GetActiveScene().buildIndex;
        if (scene == 0)
            BuildMainMenu();
        else
            BuildGameUI();
    }

    private void Start()
    {
        int scene = SceneManager.GetActiveScene().buildIndex;
        if (scene != 0)
        {
            WireAllButtons();
            cachedCarryController = Object.FindFirstObjectByType<PlayerCarryController>();

            HudLiveFeed hud = Object.FindFirstObjectByType<HudLiveFeed>();
            if (hud != null)
                hud.enabled = false;
        }
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
            return;

        if (objectiveText == null && timerText == null && remainingText == null)
            return;

        if (PauseMenu.paused)
            return;

        MissionManager mm = MissionManager.Instance;
        if (mm == null || mm.MissionEnded)
            return;

        if (cachedCarryController == null)
            cachedCarryController = Object.FindFirstObjectByType<PlayerCarryController>();

        int saved = mm.CiviliansSaved;
        int mustSave = mm.CiviliansMustBeSaved;
        int carrying = cachedCarryController != null ? cachedCarryController.CarryingCount : 0;
        int maxCarry = cachedCarryController != null ? cachedCarryController.MaxCarryCapacity : 10;
        int left = Mathf.Max(0, mustSave - saved - carrying);

        if (objectiveText != null)
            objectiveText.text = $"SAVED  {saved} / {mustSave}    CARRYING  {carrying} / {maxCarry}";

        if (remainingText != null)
        {
            if (left == 0 && carrying == 0 && saved >= mustSave)
                remainingText.text = "All civilians rescued!";
            else if (left == 0 && carrying > 0)
                remainingText.text = "Return to safe zone!";
            else
                remainingText.text = $"{left} civilian{(left == 1 ? "" : "s")} still out there";
        }

        if (timerText != null)
        {
            float t = mm.TimeRemaining;
            int min = Mathf.FloorToInt(t / 60f);
            int sec = Mathf.FloorToInt(t % 60f);
            timerText.text = $"MISSION TIME  {min:00}:{sec:00}";
            timerText.color = t <= 15f
                ? Color.Lerp(ColDanger, ColAccent, Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f)))
                : ColAccent;
        }
    }

    private void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));
        }
    }

    private void BuildCanvas()
    {
        if (targetCanvas != null)
        {
            canvas = targetCanvas;
            return;
        }

        canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
            return;

        GameObject go = new GameObject("MasterCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler cs = go.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;
    }

    private void ClearOldCanvasChildren()
    {
        if (canvas == null)
            return;

        string[] managed =
        {
            "Pause Menu", "PauseMenu", "PausePanel",
            "Options", "Options Menu", "OptionsUI", "OptionsPanel",
            "WinPanel", "LosePanel",
            "GameUI", "MissionHUD",
            "MainMenuPanel",
            "UI", "HUD", "GameHUD", "MissionStatus"
        };

        List<GameObject> toDestroy = new List<GameObject>();
        foreach (Transform child in canvas.transform)
        {
            foreach (string name in managed)
            {
                if (child.name == name)
                {
                    toDestroy.Add(child.gameObject);
                    break;
                }
            }
        }

        foreach (GameObject go in toDestroy)
            DestroyImmediate(go);
    }

    private void BuildMainMenu()
    {
        mainMenuPanel = MakePanel("MainMenuPanel", canvas.transform,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            ColBg);

        AddGradientOverlay(mainMenuPanel.transform);

        GameObject card = MakeContainer("MenuCard", mainMenuPanel.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(420f, 560f),
            ColPanel);
        AddOutline(card, ColAccent, 1.5f);

        float yPos = 180f;
        TMP_Text logo = MakeText(card.transform, "GameTitle",
            "RESCUE\nOPERATION", 54f, ColAccent,
            TextAlignmentOptions.Center,
            new Vector2(0f, yPos), new Vector2(380f, 130f));
        logo.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        logo.lineSpacing = -10f;

        MakeText(card.transform, "Tagline",
            "save them. every second counts.", 16f, ColTextDim,
            TextAlignmentOptions.Center,
            new Vector2(0f, 80f), new Vector2(360f, 30f));

        MakeDivider(card.transform, new Vector2(0f, 46f), new Vector2(340f, 1f));

        MakeMenuButton(card.transform, "PlayButton", "PLAY GAME",
            new Vector2(0f, -20f), new Vector2(300f, 62f),
            ColBtn, ColBtnHover, () => SceneManager.LoadScene(1));

        MakeMenuButton(card.transform, "QuitButton", "QUIT",
            new Vector2(0f, -98f), new Vector2(300f, 62f),
            ColPanelDark, ColDanger, () => Application.Quit());

        MakeText(card.transform, "Version",
            "v1.0", 12f, ColTextDim,
            TextAlignmentOptions.Right,
            new Vector2(148f, -248f), new Vector2(80f, 20f));
    }

    private void AddGradientOverlay(Transform parent)
    {
        GameObject go = new GameObject("BgOverlay",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        go.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.22f, 0.35f);
    }

    private void BuildGameUI()
    {
        gameUIRoot = new GameObject("GameUI", typeof(RectTransform));
        gameUIRoot.transform.SetParent(canvas.transform, false);

        RectTransform grt = gameUIRoot.GetComponent<RectTransform>();
        grt.anchorMin = Vector2.zero;
        grt.anchorMax = Vector2.one;
        grt.offsetMin = Vector2.zero;
        grt.offsetMax = Vector2.zero;

        BuildHUD();
        BuildCrosshair();
        BuildInteractionPrompt();
        BuildPauseMenu();
        BuildOptionsPanel();
        BuildMissionEndPanels();
    }

    private void BuildHUD()
    {
        GameObject hudPanel = new GameObject("MissionHUD",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        hudPanel.transform.SetParent(gameUIRoot.transform, false);

        RectTransform hudRt = hudPanel.GetComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0f, 1f);
        hudRt.anchorMax = new Vector2(0f, 1f);
        hudRt.pivot = new Vector2(0f, 1f);
        hudRt.anchoredPosition = new Vector2(14f, -14f);
        hudRt.sizeDelta = new Vector2(195f, 52f);

        Image bg = hudPanel.GetComponent<Image>();
        bg.color = new Color(0.03f, 0.06f, 0.10f, 0.88f);
        AddOutline(hudPanel, new Color(1f, 0.88f, 0.40f, 0.7f), 1f);

        GameObject topBar = new GameObject("TopBar",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        topBar.transform.SetParent(hudPanel.transform, false);

        RectTransform tbRt = topBar.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0f, 1f);
        tbRt.anchorMax = new Vector2(1f, 1f);
        tbRt.pivot = new Vector2(0f, 1f);
        tbRt.anchoredPosition = Vector2.zero;
        tbRt.sizeDelta = new Vector2(0f, 2f);
        topBar.GetComponent<Image>().color = ColAccent;

        timerText = new GameObject("TimerText",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        timerText.transform.SetParent(hudPanel.transform, false);

        RectTransform timerRt = timerText.GetComponent<RectTransform>();
        timerRt.anchorMin = new Vector2(0f, 1f);
        timerRt.anchorMax = new Vector2(1f, 1f);
        timerRt.pivot = new Vector2(0f, 1f);
        timerRt.anchoredPosition = new Vector2(0f, -2f);
        timerRt.sizeDelta = new Vector2(0f, 28f);

        timerText.text = "MISSION TIME  01:00";
        timerText.fontSize = 14f;
        timerText.color = ColAccent;
        timerText.fontStyle = FontStyles.Bold;
        timerText.alignment = TextAlignmentOptions.Center;
        timerText.textWrappingMode = TextWrappingModes.NoWrap;
        timerText.raycastTarget = false;

        remainingText = new GameObject("RemainingText",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        remainingText.transform.SetParent(hudPanel.transform, false);

        RectTransform remRt = remainingText.GetComponent<RectTransform>();
        remRt.anchorMin = new Vector2(0f, 0f);
        remRt.anchorMax = new Vector2(1f, 0f);
        remRt.pivot = new Vector2(0f, 0f);
        remRt.anchoredPosition = new Vector2(0f, 6f);
        remRt.sizeDelta = new Vector2(0f, 18f);

        remainingText.text = "10 civilians still out there";
        remainingText.fontSize = 10f;
        remainingText.color = new Color(0.75f, 0.75f, 0.75f, 1f);
        remainingText.fontStyle = FontStyles.Normal;
        remainingText.alignment = TextAlignmentOptions.Center;
        remainingText.textWrappingMode = TextWrappingModes.NoWrap;
        remainingText.raycastTarget = false;

        objectiveText = null;
    }

    private void BuildCrosshair()
    {
        GameObject xhair = new GameObject("Crosshair", typeof(RectTransform));
        xhair.transform.SetParent(gameUIRoot.transform, false);

        RectTransform rt = xhair.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(16f, 16f);
        rt.anchoredPosition = Vector2.zero;

        float arm = 5f;
        float thick = 1.5f;
        float gap = 3f;

        MakeCrosshairArm(xhair.transform, "T", new Vector2(0f, gap + arm * 0.5f), new Vector2(thick, arm));
        MakeCrosshairArm(xhair.transform, "B", new Vector2(0f, -gap - arm * 0.5f), new Vector2(thick, arm));
        MakeCrosshairArm(xhair.transform, "R", new Vector2(gap + arm * 0.5f, 0f), new Vector2(arm, thick));
        MakeCrosshairArm(xhair.transform, "L", new Vector2(-gap - arm * 0.5f, 0f), new Vector2(arm, thick));
    }

    private void MakeCrosshairArm(Transform parent, string id, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject("Arm_" + id,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        go.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.82f);
    }

    private void BuildInteractionPrompt()
    {
        GameObject bar = new GameObject("InteractionBar", typeof(RectTransform));
        bar.transform.SetParent(gameUIRoot.transform, false);

        RectTransform rt = bar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 70f);
        rt.sizeDelta = new Vector2(500f, 36f);

        MakeText(bar.transform, "InteractionText",
            string.Empty, 18f, ColText,
            TextAlignmentOptions.Center,
            Vector2.zero, new Vector2(500f, 36f));
    }

    private void BuildPauseMenu()
    {
        pauseMenuPanel = MakePanel("Pause Menu", canvas.transform,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            new Color(0.02f, 0.04f, 0.08f, 0.88f));

        GameObject card = MakeContainer("PauseCard", pauseMenuPanel.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(400f, 580f),
            ColPanel);
        AddOutline(card, ColAccent, 1.5f);

        GameObject strip = MakePanel("Strip", card.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            Vector2.zero, Vector2.zero, ColAccent);

        RectTransform stripRt = strip.GetComponent<RectTransform>();
        stripRt.pivot = new Vector2(0f, 1f);
        stripRt.sizeDelta = new Vector2(0f, 38f);
        stripRt.anchoredPosition = Vector2.zero;

        MakeText(strip.transform, "PauseLabel",
            "PAUSED", 18f, ColPanelDark,
            TextAlignmentOptions.Center,
            Vector2.zero, new Vector2(400f, 38f))
            .fontStyle = FontStyles.Bold | FontStyles.UpperCase;

        float btnY = 110f;
        float step = 80f;

        btnResume = MakeMenuButton(card.transform, "ResumeButton", "RESUME",
            new Vector2(0f, btnY), new Vector2(300f, 58f),
            ColSuccess, new Color(0.10f, 0.75f, 0.35f, 1f), null);

        btnOptions = MakeMenuButton(card.transform, "OptionsButton", "OPTIONS",
            new Vector2(0f, btnY - step), new Vector2(300f, 58f),
            ColBtn, ColBtnHover, null);

        btnMainMenu = MakeMenuButton(card.transform, "MainMenuButton", "MAIN MENU",
            new Vector2(0f, btnY - step * 2), new Vector2(300f, 58f),
            ColBtn, ColBtnHover, null);

        btnQuitPause = MakeMenuButton(card.transform, "QuitButton", "QUIT GAME",
            new Vector2(0f, btnY - step * 3), new Vector2(300f, 58f),
            ColPanelDark, ColDanger, null);

        MakeText(card.transform, "PauseHint",
            "Press left secondary button to resume", 13f, ColTextDim,
            TextAlignmentOptions.Center,
            new Vector2(0f, -248f), new Vector2(360f, 24f));

        pauseMenuPanel.SetActive(false);
    }

    private void BuildOptionsPanel()
    {
        optionsPanel = MakePanel("Options", canvas.transform,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            new Color(0.02f, 0.04f, 0.08f, 0.88f));

        GameObject card = MakeContainer("OptionsCard", optionsPanel.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(480f, 500f),
            ColPanel);
        AddOutline(card, ColAccent2, 1.5f);

        GameObject strip = MakePanel("Strip", card.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            Vector2.zero, Vector2.zero, ColAccent2);

        RectTransform srt = strip.GetComponent<RectTransform>();
        srt.pivot = new Vector2(0f, 1f);
        srt.sizeDelta = new Vector2(0f, 38f);
        srt.anchoredPosition = Vector2.zero;

        MakeText(strip.transform, "OptionsLabel",
            "OPTIONS", 18f, ColPanelDark,
            TextAlignmentOptions.Center,
            Vector2.zero, new Vector2(480f, 38f))
            .fontStyle = FontStyles.Bold | FontStyles.UpperCase;

        MakeText(card.transform, "VolLabel",
            "MASTER VOLUME", 15f, ColAccent,
            TextAlignmentOptions.Left,
            new Vector2(-200f, 110f), new Vector2(380f, 26f))
            .fontStyle = FontStyles.Bold;

        volumeSlider = MakeSlider(card.transform, "VolSlider",
            new Vector2(0f, 70f), new Vector2(360f, 28f),
            0.75f, 0f, 1f,
            ColAccent);

        MakeDivider(card.transform, new Vector2(0f, 10f), new Vector2(420f, 1f));

        MakeText(card.transform, "ControlsHeader",
            "VR CONTROLS", 13f, ColTextDim,
            TextAlignmentOptions.Center,
            new Vector2(0f, -20f), new Vector2(420f, 22f))
            .fontStyle = FontStyles.Bold | FontStyles.UpperCase;

        string controls =
            "Left Stick  Move\n" +
            "Stick Click  Sprint\n" +
            "Right Trigger  Web Swing\n" +
            "A Button  Jump / Interact\n" +
            "Push Left Stick Forward On Wall  Climb\n" +
            "Left Secondary Button  Pause";

        MakeText(card.transform, "ControlsText",
            controls, 12f, ColTextDim,
            TextAlignmentOptions.Center,
            new Vector2(0f, -95f), new Vector2(430f, 120f));

        btnBack = MakeMenuButton(card.transform, "BackButton", "BACK",
            new Vector2(0f, -190f), new Vector2(260f, 52f),
            ColBtn, ColBtnHover, null);

        optionsPanel.SetActive(false);
    }

    private void BuildMissionEndPanels()
    {
        winPanel = BuildEndPanel("WinPanel",
            "MISSION\nCOMPLETE",
            ColSuccess,
            new Color(0.04f, 0.14f, 0.08f, 0.95f));

        losePanel = BuildEndPanel("LosePanel",
            "MISSION\nFAILED",
            ColDanger,
            new Color(0.14f, 0.04f, 0.05f, 0.95f));

        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    private GameObject BuildEndPanel(string id, string title, Color accentColor, Color bgColor)
    {
        GameObject panel = MakePanel(id, canvas.transform,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, bgColor);

        GameObject card = MakeContainer("Card", panel.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(460f, 500f),
            ColPanel);
        AddOutline(card, accentColor, 2f);

        GameObject strip = MakePanel("Strip", card.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            Vector2.zero, Vector2.zero, accentColor);

        RectTransform srt = strip.GetComponent<RectTransform>();
        srt.pivot = new Vector2(0f, 1f);
        srt.sizeDelta = new Vector2(0f, 6f);
        srt.anchoredPosition = Vector2.zero;

        TMP_Text titleText = MakeText(card.transform, "Title",
            title, 56f, ColText,
            TextAlignmentOptions.Center,
            new Vector2(0f, 130f), new Vector2(420f, 140f));
        titleText.fontStyle = FontStyles.Bold;
        titleText.lineSpacing = -10f;

        MakeDivider(card.transform, new Vector2(0f, 42f), new Vector2(380f, 1f));

        string btnLabel = id == "WinPanel" ? "PLAY AGAIN" : "RETRY MISSION";
        MakeMenuButton(card.transform, "PrimaryButton", btnLabel,
            new Vector2(0f, -50f), new Vector2(320f, 62f),
            ColBtn, accentColor, null);

        MakeMenuButton(card.transform, "MenuButton", "MAIN MENU",
            new Vector2(0f, -130f), new Vector2(320f, 62f),
            ColPanelDark, ColBtnHover, null);

        return panel;
    }

    private void WireAllButtons()
    {
        PauseMenu pm = pauseMenuScript != null
            ? pauseMenuScript
            : Object.FindFirstObjectByType<PauseMenu>();

        if (pm == null)
        {
            GameObject pmGo = new GameObject("PauseMenuController");
            pm = pmGo.AddComponent<PauseMenu>();
        }

        pm.pauseMenuUI = pauseMenuPanel;
        pm.gameUI = gameUIRoot;
        pm.optionsUI = optionsPanel;

        BindDirect(btnResume, pm.Resume);
        BindDirect(btnOptions, pm.OpenOptions);
        BindDirect(btnMainMenu, pm.MainMenu);
        BindDirect(btnQuitPause, pm.QuitGame);
        BindDirect(btnBack, pm.BackToPause);

        if (volumeSlider != null)
        {
            Volume vol = volumeScript != null
                ? volumeScript
                : Object.FindFirstObjectByType<Volume>();

            if (vol != null && vol.audioMixer != null)
            {
                volumeSlider.onValueChanged.RemoveAllListeners();
                volumeSlider.onValueChanged.AddListener((v) =>
                {
                    float db = v > 0.0001f ? Mathf.Log10(v) * 20f : -80f;
                    vol.audioMixer.SetFloat("Volume", db);
                });
            }
        }

        MissionManager mm = missionManagerScript != null
            ? missionManagerScript
            : Object.FindFirstObjectByType<MissionManager>();

        MissionEndBridge bridge = null;
        if (mm != null)
        {
            bridge = mm.gameObject.GetComponent<MissionEndBridge>()
                     ?? mm.gameObject.AddComponent<MissionEndBridge>();
            bridge.Init(mm, winPanel, losePanel, gameUIRoot);
        }

        if (bridge != null)
        {
            BindButton(winPanel, "PrimaryButton", bridge.RestartScene);
            BindButton(winPanel, "MenuButton", bridge.BackToMenu);
            BindButton(losePanel, "PrimaryButton", bridge.RestartScene);
            BindButton(losePanel, "MenuButton", bridge.BackToMenu);
        }

        PlayerRescueInteractor pri = Object.FindFirstObjectByType<PlayerRescueInteractor>();
        Transform interactionBarTf = gameUIRoot != null
            ? gameUIRoot.transform.Find("InteractionBar/InteractionText")
            : null;
        TMP_Text interactionText = interactionBarTf != null
            ? interactionBarTf.GetComponent<TMP_Text>()
            : null;

        if (pri != null && interactionText != null)
        {
            InteractionTextBridge itb =
                pri.gameObject.GetComponent<InteractionTextBridge>()
                ?? pri.gameObject.AddComponent<InteractionTextBridge>();
            itb.Init(pri, interactionText);
        }
    }

    private void BindDirect(Button btn, UnityAction action)
    {
        if (btn == null || action == null)
            return;

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }

    private void BindButton(GameObject root, string buttonName, UnityAction action)
    {
        if (root == null || action == null)
            return;

        Button[] all = root.GetComponentsInChildren<Button>(true);
        foreach (Button btn in all)
        {
            if (btn.name == buttonName)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(action);
                return;
            }
        }

        Debug.LogWarning($"[GameUISetup] Could not find button '{buttonName}' under '{root.name}'");
    }

    private GameObject MakePanel(string id, Transform parent,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax,
        Color color)
    {
        GameObject go = new GameObject(id,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        go.GetComponent<Image>().color = color;
        return go;
    }

    private GameObject MakeContainer(string id, Transform parent,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 size,
        Color color)
    {
        GameObject go = new GameObject(id,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        go.GetComponent<Image>().color = color;
        return go;
    }

    private TMP_Text MakeText(Transform parent, string id,
        string content, float fontSize, Color color,
        TextAlignmentOptions alignment,
        Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(id,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        TMP_Text txt = go.GetComponent<TextMeshProUGUI>();
        txt.text = content;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = alignment;
        txt.raycastTarget = false;
        txt.enableWordWrapping = true;

        return txt;
    }

    private void MakeDivider(Transform parent, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject("Divider",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        go.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.06f);
    }

    private Button MakeMenuButton(Transform parent, string id, string label,
        Vector2 anchoredPos, Vector2 size,
        Color baseColor, Color hoverColor, UnityAction onClick)
    {
        GameObject go = new GameObject(id,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = baseColor;

        Button btn = go.GetComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = baseColor;
        colors.highlightedColor = hoverColor;
        colors.selectedColor = hoverColor;
        colors.pressedColor = new Color(baseColor.r * 0.8f, baseColor.g * 0.8f, baseColor.b * 0.8f, 1f);
        colors.disabledColor = new Color(0.25f, 0.25f, 0.25f, 0.5f);
        btn.colors = colors;

        if (onClick != null)
            btn.onClick.AddListener(onClick);

        AddOutline(go, new Color(1f, 1f, 1f, 0.05f), 1f);

        TMP_Text txt = MakeText(go.transform, "Label",
            label, 22f, ColText,
            TextAlignmentOptions.Center,
            Vector2.zero, size);
        txt.fontStyle = FontStyles.Bold;
        txt.raycastTarget = false;

        return btn;
    }

    private Slider MakeSlider(Transform parent, string id,
        Vector2 anchoredPos, Vector2 size,
        float defaultValue, float minValue, float maxValue,
        Color accentColor)
    {
        GameObject root = new GameObject(id, typeof(RectTransform));
        root.transform.SetParent(parent, false);

        RectTransform rootRt = root.GetComponent<RectTransform>();
        rootRt.anchorMin = new Vector2(0.5f, 0.5f);
        rootRt.anchorMax = new Vector2(0.5f, 0.5f);
        rootRt.pivot = new Vector2(0.5f, 0.5f);
        rootRt.anchoredPosition = anchoredPos;
        rootRt.sizeDelta = size;

        GameObject bg = new GameObject("Background",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bg.transform.SetParent(root.transform, false);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.25f);
        bgRt.anchorMax = new Vector2(1f, 0.75f);
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.10f);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(root.transform, false);
        RectTransform fillAreaRt = fillArea.GetComponent<RectTransform>();
        fillAreaRt.anchorMin = new Vector2(0f, 0f);
        fillAreaRt.anchorMax = new Vector2(1f, 1f);
        fillAreaRt.offsetMin = new Vector2(10f, 0f);
        fillAreaRt.offsetMax = new Vector2(-10f, 0f);

        GameObject fill = new GameObject("Fill",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fill.GetComponent<RectTransform>();
        fillRt.anchorMin = new Vector2(0f, 0.25f);
        fillRt.anchorMax = new Vector2(1f, 0.75f);
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = accentColor;

        GameObject handleSlideArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleSlideArea.transform.SetParent(root.transform, false);
        RectTransform handleAreaRt = handleSlideArea.GetComponent<RectTransform>();
        handleAreaRt.anchorMin = new Vector2(0f, 0f);
        handleAreaRt.anchorMax = new Vector2(1f, 1f);
        handleAreaRt.offsetMin = new Vector2(10f, 0f);
        handleAreaRt.offsetMax = new Vector2(-10f, 0f);

        GameObject handle = new GameObject("Handle",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        handle.transform.SetParent(handleSlideArea.transform, false);
        RectTransform handleRt = handle.GetComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(20f, 20f);
        handle.GetComponent<Image>().color = ColText;

        Slider slider = root.AddComponent<Slider>();
        slider.fillRect = fillRt;
        slider.handleRect = handleRt;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.value = defaultValue;

        return slider;
    }

    private void AddOutline(GameObject go, Color color, float width)
    {
        Outline o = go.GetComponent<Outline>() ?? go.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(width, -width);
    }
}


/// <summary>
/// Polls MissionManager and shows Win/Lose panels without direct serialized
/// references inside MissionManager.
/// VR-only version: no cursor state changes.
/// </summary>
public class MissionEndBridge : MonoBehaviour
{
    private MissionManager mm;
    private GameObject winPanel;
    private GameObject losePanel;
    private GameObject gameUIRoot;
    private bool wasEnded;

    public void Init(MissionManager manager, GameObject win, GameObject lose, GameObject gameUI)
    {
        mm = manager;
        winPanel = win;
        losePanel = lose;
        gameUIRoot = gameUI;
    }

    private void Update()
    {
        if (mm == null || wasEnded)
            return;

        if (!mm.MissionEnded)
            return;

        wasEnded = true;
        bool won = mm.CiviliansSaved >= mm.CiviliansMustBeSaved;

        if (won && winPanel != null)
        {
            winPanel.SetActive(true);
            winPanel.transform.SetAsLastSibling();
        }

        if (!won && losePanel != null)
        {
            losePanel.SetActive(true);
            losePanel.transform.SetAsLastSibling();
        }

        if (gameUIRoot != null)
            gameUIRoot.SetActive(false);

        // VR-only: no cursor unlock/show here
        Time.timeScale = 0f;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}

/// <summary>
/// Pushes the generated interaction TMP_Text into PlayerRescueInteractor
/// without needing public serialized access to the private field.
/// </summary>
public class InteractionTextBridge : MonoBehaviour
{
    private PlayerRescueInteractor interactor;
    private TMP_Text textComponent;
    private System.Reflection.FieldInfo field;

    public void Init(PlayerRescueInteractor pri, TMP_Text txt)
    {
        interactor = pri;
        textComponent = txt;
        field = typeof(PlayerRescueInteractor).GetField(
            "interactionText",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);

        if (field != null)
            field.SetValue(interactor, textComponent);
    }
}