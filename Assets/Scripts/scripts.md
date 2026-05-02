# Scripts.md — Detailed Overview of All Scripts

This document provides a detailed explanation of each script in the `Assets/Scripts` folder of the Spider-Man Swinging Simulator project. It covers the purpose, main functions, and how/when each script is called or interacts with the game flow.

---


## 1. FirstPerson.cs
- **Purpose:** Handles first-person camera control, including mouse look and camera effects (FOV, tilt).
- **Key Functions & Snippets:**
  - `void Awake()`
    ```csharp
    private void Awake() {
        cachedCamera = GetComponent<Camera>();
        if (cachedCamera == null) cachedCamera = GetComponentInChildren<Camera>(true);
        if (camHolder == null) camHolder = transform;
        if (orientation == null) {
            PlayerMovement movement = GetComponentInParent<PlayerMovement>();
            orientation = movement != null && movement.orientation != null ? movement.orientation : transform;
        }
    }
    ```
  - `void Update()`
    ```csharp
    void Update() {
        if (camHolder == null || orientation == null) return;
        if (UnityEngine.XR.XRSettings.enabled) return;
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;
        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        camHolder.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
    ```
  - `public void DoFov(float endValue)`
    ```csharp
    public void DoFov(float endValue) {
        #if !UNITY_ANDROID
        if (cachedCamera == null) return;
        cachedCamera.DOKill(false);
        cachedCamera.DOFieldOfView(endValue, 0.25f).SetTarget(cachedCamera);
        #endif
    }
    ```
  - `public void DoTilt(float zTilt)`
    ```csharp
    public void DoTilt(float zTilt) {
        transform.DOKill(false);
        transform.DOLocalRotate(new Vector3(0, 0, zTilt), 0.25f).SetTarget(transform);
    }
    ```
- **When Called:**
  - Runs every frame for camera control.
  - FOV/tilt called by movement or effects scripts.
  - Disabled in VR/XR mode.


## 2. GameUISetup.cs
- **Purpose:** Dynamically builds and manages all runtime UI (main menu, HUD, pause/options, mission end panels).
- **Key Functions & Snippets:**
  - `void Awake()`
    ```csharp
    private void Awake() {
        EnsureEventSystem();
        BuildCanvas();
        ClearOldCanvasChildren();
        int scene = SceneManager.GetActiveScene().buildIndex;
        if (scene == 0) BuildMainMenu();
        else BuildGameUI();
    }
    ```
  - `void Update()`
    ```csharp
    private void Update() {
        if (SceneManager.GetActiveScene().buildIndex == 0) return;
        if (objectiveText == null && timerText == null && remainingText == null) return;
        if (PauseMenu.paused) return;
        MissionManager mm = MissionManager.Instance;
        if (mm == null || mm.MissionEnded) return;
        if (cachedCarryController == null) cachedCarryController = Object.FindFirstObjectByType<PlayerCarryController>();
        int saved = mm.CiviliansSaved;
        int mustSave = mm.CiviliansMustBeSaved;
        int carrying = cachedCarryController != null ? cachedCarryController.CarryingCount : 0;
        int maxCarry = cachedCarryController != null ? cachedCarryController.MaxCarryCapacity : 10;
        int left = Mathf.Max(0, mustSave - saved - carrying);
        if (objectiveText != null)
            objectiveText.text = $"SAVED  {saved} / {mustSave}    CARRYING  {carrying} / {maxCarry}";
        if (remainingText != null) {
            if (left == 0 && carrying == 0 && saved >= mustSave)
                remainingText.text = "All civilians rescued!";
            else if (left == 0 && carrying > 0)
                remainingText.text = "Return to safe zone!";
            else
                remainingText.text = $"{left} civilian{(left == 1 ? "" : "s")} still out there";
        }
        if (timerText != null) {
            float t = mm.TimeRemaining;
            int min = Mathf.FloorToInt(t / 60f);
            int sec = Mathf.FloorToInt(t % 60f);
            timerText.text = $"MISSION TIME  {min:00}:{sec:00}";
            timerText.color = t <= 15f
                ? Color.Lerp(ColDanger, ColAccent, Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f)))
                : ColAccent;
        }
    }
    ```
  - `private void BuildMainMenu()`
    ```csharp
    private void BuildMainMenu() {
        mainMenuPanel = MakePanel("MainMenuPanel", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, ColBg);
        AddGradientOverlay(mainMenuPanel.transform);
        GameObject card = MakeContainer("MenuCard", mainMenuPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420f, 560f), ColPanel);
        AddOutline(card, ColAccent, 1.5f);
        float yPos = 180f;
        TMP_Text logo = MakeText(card.transform, "GameTitle", "RESCUE\nOPERATION", 54f, ColAccent, TextAlignmentOptions.Center, new Vector2(0f, yPos), new Vector2(380f, 130f));
        logo.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        logo.lineSpacing = -10f;
        MakeText(card.transform, "Tagline", "save them. every second counts.", 16f, ColTextDim, TextAlignmentOptions.Center, new Vector2(0f, 80f), new Vector2(360f, 30f));
        MakeDivider(card.transform, new Vector2(0f, 46f), new Vector2(340f, 1f));
        MakeMenuButton(card.transform, "PlayButton", "PLAY GAME", new Vector2(0f, -20f), new Vector2(300f, 62f), ColBtn, ColBtnHover, () => SceneManager.LoadScene(1));
        MakeMenuButton(card.transform, "QuitButton", "QUIT", new Vector2(0f, -98f), new Vector2(300f, 62f), ColPanelDark, ColDanger, () => Application.Quit());
        MakeText(card.transform, "Version", "v1.0", 12f, ColTextDim, TextAlignmentOptions.Right, new Vector2(148f, -248f), new Vector2(80f, 20f));
    }
    ```
- **When Called:**
  - Instantiated at scene load (via `RuntimeGameBootstrap`).
  - Updates UI every frame in mission scenes.


## 3. HudLiveFeed.cs
- **Purpose:** Updates HUD text for timer and civilians remaining.
- **Key Functions & Snippets:**
  - `void Update()`
    ```csharp
    private void Update() {
        if (missionManager == null) return;
        if (PauseMenu.paused || missionManager.MissionEnded) return;
        int saved = missionManager.CiviliansSaved;
        int mustSave = missionManager.CiviliansMustBeSaved;
        if (timerText != null) {
            float t = missionManager.TimeRemaining;
            int min = Mathf.FloorToInt(t / 60f);
            int sec = Mathf.FloorToInt(t % 60f);
            timerText.text = $"MISSION TIME  {min:00}:{sec:00}";
        }
        if (objectiveText != null) {
            objectiveText.text = $"SAVED  {saved} / {mustSave}";
        }
    }
    ```
- **When Called:**
  - Every frame during missions (if enabled).
  - Disabled if mission ends or paused.


## 4. MainMenu.cs
- **Purpose:** Handles main menu button actions and styles menu UI.
- **Key Functions & Snippets:**
  - `public void PlayGame()`
    ```csharp
    public void PlayGame() {
        SceneManager.LoadScene(1);
    }
    ```
  - `public void QuitGame()`
    ```csharp
    public void QuitGame() {
        Application.Quit();
    }
    ```
  - `private void StyleMenuCanvas()`
    ```csharp
    private void StyleMenuCanvas() {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        Button[] buttons = canvas.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++) {
            Button button = buttons[i];
            if (button == null) continue;
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            string labelText = label != null ? label.text : button.name;
            UiTheme.StyleButton(button, labelText);
        }
    }
    ```
- **When Called:**
  - On main menu scene load.
  - Button clicks.


## 5. MissionManager.cs
- **Purpose:** Central mission state controller (timer, win/lose, civilians saved).
- **Key Functions & Snippets:**
  - `void Update()`
    ```csharp
    private void Update() {
        if (missionEnded || PauseMenu.paused) return;
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f) {
            timeRemaining = 0f;
            LoseMission();
        }
    }
    ```
  - `public void RegisterDelivered(int count)`
    ```csharp
    public void RegisterDelivered(int count) {
        if (missionEnded) return;
        civiliansSaved += count;
        if (civiliansSaved >= civiliansToSave) WinMission();
    }
    ```
  - `private void WinMission()`
    ```csharp
    private void WinMission() {
        if (missionEnded) return;
        missionEnded = true;
        EndMissionTimeHandling();
        if (carryController != null) carryController.DropAll();
    }
    ```
  - `private void LoseMission()`
    ```csharp
    private void LoseMission() {
        if (missionEnded) return;
        missionEnded = true;
        EndMissionTimeHandling();
    }
    ```
- **When Called:**
  - Instantiated at scene load.
  - Updated every frame during missions.
  - Called by rescue/safe zone scripts.


## 6. MissionUI.cs
- **Purpose:** (Deprecated) Previously updated HUD; now disabled. Exists to avoid missing script errors.
- **Key Functions & Snippets:**
  - `void Awake()`
    ```csharp
    private void Awake() {
        enabled = false;
    }
    ```
- **When Called:** Never used; can be deleted.


## 7. PauseMenu.cs
- **Purpose:** Manages pause menu, options, and pausing logic (including XR input).
- **Key Functions & Snippets:**
  - `void Start()`
    ```csharp
    private void Start() {
        paused = false;
        Time.timeScale = 1f;
        RefreshReferencesAndBindings();
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (optionsUI != null) optionsUI.SetActive(false);
        if (gameUI != null) gameUI.SetActive(true);
    }
    ```
  - `void Update()`
    ```csharp
    private void Update() {
        if (!HasCorePauseReferences || !buttonsBound) RefreshReferencesAndBindings();
        if (WasPausePressedThisFrame()) {
            if (!HasCorePauseReferences) return;
            if (paused) Resume();
            else Pause();
        }
    }
    ```
- **When Called:**
  - Every frame in mission scenes.
  - On pause input (e.g., XR controller button).


## 8. PlayerCarryController.cs
- **Purpose:** Handles logic for carrying rescued civilians.
- **Key Functions & Snippets:**
  - `public bool TryCarry(RescueTarget target)`
    ```csharp
    public bool TryCarry(RescueTarget target) {
        if (target == null || !CanCarryMore || carriedTargets.Contains(target)) return false;
        carriedTargets.Add(target);
        target.BeginCarry(this, carriedTargets.Count - 1);
        return true;
    }
    ```
  - `public void DepositAll(SafeZoneTrigger safeZone)`
    ```csharp
    public void DepositAll(SafeZoneTrigger safeZone) {
        if (safeZone == null || carriedTargets.Count == 0) return;
        RescueTarget[] toDeposit = carriedTargets.ToArray();
        carriedTargets.Clear();
        for (int i = 0; i < toDeposit.Length; i++) {
            if (toDeposit[i] != null) safeZone.Deposit(toDeposit[i]);
        }
    }
    ```
  - `public void DropAll()`
    ```csharp
    public void DropAll() {
        RescueTarget[] toDrop = carriedTargets.ToArray();
        carriedTargets.Clear();
        foreach (RescueTarget target in toDrop) {
            if (target != null) target.Drop();
        }
    }
    ```
- **When Called:**
  - When player interacts with civilians or enters safe zone.


## 9. PlayerMovement.cs
- **Purpose:** Controls player movement, including walking, sprinting, jumping, and XR input.
- **Key Functions & Snippets:**
  - Handles movement state, input, and physics (see code for details).
- **When Called:**
  - Every frame for player movement.


## 10. PlayerRescueInteractor.cs
- **Purpose:** Detects and handles player interaction with rescue targets (civilians).
- **Key Functions & Snippets:**
  - `void Update()`
  ```csharp
  private void Update() {
    AutoResolveReferences();
    if (MissionManager.Instance != null && MissionManager.Instance.MissionEnded) {
      currentTarget = null;
      SetInteractionText("");
      return;
    }
    DetectTarget();
    if (currentTarget != null) {
      if (carryController != null && !carryController.CanCarryMore) {
        SetInteractionText("Carry full. Return to safe zone.");
      } else {
        SetInteractionText(currentTarget.PromptText);
      }
      if (WasInteractPressedThisFrame() && carryController != null) {
        currentTarget.TryPickup(carryController);
      }
    } else {
      SetInteractionText("");
    }
  }
  ```
- **When Called:**
  - Every frame during missions.


## 11. RescueTarget.cs
- **Purpose:** Represents a civilian to be rescued; manages pickup/carry/deposit logic.
- **Key Functions & Snippets:**
  - `public bool TryPickup(PlayerCarryController carrier)`
    ```csharp
    public bool TryPickup(PlayerCarryController carrier) {
        if (carrier == null || rescued || carried || MissionManager.Instance == null || MissionManager.Instance.MissionEnded) return false;
        if (!carrier.TryCarry(this)) return false;
        return true;
    }
    ```
  - `public void BeginCarry(PlayerCarryController carrier, int carryIndex)`
    ```csharp
    public void BeginCarry(PlayerCarryController carrier, int carryIndex) {
        currentCarrier = carrier;
        carried = true;
        rescued = false;
        if (targetRigidbody != null) {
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
    ```
- **When Called:**
  - When player interacts or deposits in safe zone.


## 12. RuntimeGameBootstrap.cs
- **Purpose:** Ensures core scene objects (UI, player components) exist after scene load.
- **Key Functions & Snippets:**
  - `private static void BootstrapCurrentScene()`
    ```csharp
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapCurrentScene() {
        EnsureCoreSceneObjects(SceneManager.GetActiveScene());
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }
    ```
- **When Called:**
  - Automatically after scene load (via Unity attribute).


## 13. SafeZoneTrigger.cs
- **Purpose:** Detects when player enters safe zone and deposits carried civilians.
- **Key Functions & Snippets:**
  - `private void OnTriggerEnter(Collider other)`
    ```csharp
    private void OnTriggerEnter(Collider other) {
        PlayerCarryController carryController = FindCarryController(other);
        if (carryController == null || carryController.CarryingCount == 0) return;
        SetZoneColor(activeColor);
        carryController.DepositAll(this);
    }
    ```
- **When Called:**
  - When player enters safe zone trigger.


## 14. UiTheme.cs
- **Purpose:** Provides static methods for consistent UI styling (panels, buttons, text).
- **Key Functions & Snippets:**
  - `public static void StylePanel(Image image, Color? color = null)`
    ```csharp
    public static void StylePanel(Image image, Color? color = null) {
        if (image == null) return;
        image.color = color ?? PanelColor;
    }
    ```
  - `public static void StyleButton(Button button, string labelText, float fontSize = 26f)`
    ```csharp
    public static void StyleButton(Button button, string labelText, float fontSize = 26f) {
        if (button == null) return;
        // ...existing code for styling button...
    }
    ```
- **When Called:**
  - By UI setup scripts (e.g., `MainMenu`, `GameUISetup`).


## 15. Volume.cs
- **Purpose:** Connects UI volume slider to the audio mixer.
- **Key Functions & Snippets:**
  - `public void SetVolume(float volume)`
    ```csharp
    public void SetVolume(float volume) {
        audioMixer.SetFloat("Volume", volume);
    }
    ```
- **When Called:**
  - When player adjusts volume slider in options.


## 16. WallClimbing.cs
- **Purpose:** Handles wall climbing logic and XR input for climbing.
- **Key Functions & Snippets:**
  - `private void Update()`
    ```csharp
    private void Update() {
        if (orientation == null || rb == null) return;
        ReadXRInput();
        WallCheck();
        StateMachine();
    }
    ```
- **When Called:**
  - Every frame for climbing checks and input.


## 17. WallRunning.cs
- **Purpose:** Handles wall running logic, including detection, movement, and XR input.
- **Key Functions & Snippets:**
  - `private void Start()`
    ```csharp
    private void Start() {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();
        if (orientation == null) orientation = pm != null && pm.orientation != null ? pm.orientation : transform;
        if (wc == null) wc = GetComponent<WallClimbing>();
    }
    ```
- **When Called:**
  - Every frame for wall running checks and input.


## 18. WebShooters.cs
- **Purpose:** Manages web swinging mechanics, including XR input and physics.
- **Key Functions & Snippets:**
  - `private void Awake()`
    ```csharp
    private void Awake() {
        lr = GetComponent<LineRenderer>();
        if (lr == null) {
            lr = gameObject.AddComponent<LineRenderer>();
            lr.widthMultiplier = 0.03f;
            lr.positionCount = 0;
        }
        if (player == null) player = transform;
        if (cameraTransform == null && cam != null) cameraTransform = cam.transform;
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (cameraTransform == null) {
            Camera childCam = GetComponentInChildren<Camera>(true);
            if (childCam != null) cameraTransform = childCam.transform;
        }
        if (cam == null && cameraTransform != null) {
            cam = cameraTransform.GetComponent<FirstPerson>();
            if (cam == null) cam = cameraTransform.GetComponentInParent<FirstPerson>();
        }
    }
    ```
- **When Called:**
  - When player uses web swing input (e.g., XR controller trigger).

---

**Game Flow Example:**
- On scene load, `RuntimeGameBootstrap` ensures all core scripts/components are present.
- `GameUISetup` builds the UI; `MissionManager` starts mission timer.
- Player moves (`PlayerMovement`), interacts with civilians (`PlayerRescueInteractor`), and carries them (`PlayerCarryController`).
- Rescued civilians are deposited in safe zones (`SafeZoneTrigger`), updating mission progress (`MissionManager`).
- UI and HUD are updated every frame by `GameUISetup` and `HudLiveFeed`.
- Special movement (wall running/climbing, web swinging) is handled by their respective scripts.
- Pausing, options, and audio are managed by `PauseMenu` and `Volume`.

---

This document covers all main scripts in detail, describing their responsibilities, main methods, and how they fit into the overall game loop and scene transitions.
