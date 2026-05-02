using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Events;
using UnityEngine.XR;

public class PauseMenu : MonoBehaviour
{
    public static bool paused = false;

    [Header("UI References")]
    public GameObject pauseMenuUI;
    public GameObject gameUI;
    public GameObject optionsUI;

    [Header("XR Pause Input")]
    public XRNode pauseHand = XRNode.LeftHand;
    public bool usePrimaryButtonForPause = false;
    public bool useSecondaryButtonForPause = true;
    public bool useMenuButtonForPause = false;

    [SerializeField] private bool verboseLogs = false;

    private bool HasCorePauseReferences => pauseMenuUI != null;
    private bool buttonsBound;
    private readonly HashSet<Button> autoBoundButtons = new HashSet<Button>();

    private bool lastPrimaryButtonState;
    private bool lastSecondaryButtonState;
    private bool lastMenuButtonState;

    private void Start()
    {
        paused = false;
        Time.timeScale = 1f;
        RefreshReferencesAndBindings();

        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);

        if (optionsUI != null)
            optionsUI.SetActive(false);

        if (gameUI != null)
            gameUI.SetActive(true);
    }

    private void Update()
    {
        if (!HasCorePauseReferences || !buttonsBound)
            RefreshReferencesAndBindings();

        if (WasPausePressedThisFrame())
        {
            if (!HasCorePauseReferences)
                return;

            if (paused)
            {
                if (optionsUI != null && optionsUI.activeSelf)
                    BackToPause();
                else
                    Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        if (pauseMenuUI == null)
            return;

        pauseMenuUI.SetActive(false);

        if (optionsUI != null)
            optionsUI.SetActive(false);

        if (gameUI != null)
            gameUI.SetActive(true);

        Time.timeScale = 1f;
        paused = false;
    }

    public void Pause()
    {
        if (!HasCorePauseReferences)
            return;

        pauseMenuUI.SetActive(true);

        if (optionsUI != null)
            optionsUI.SetActive(false);

        if (gameUI != null)
            gameUI.SetActive(false);

        Time.timeScale = 0f;
        paused = true;
    }

    public void mouseSens(float value)
    {
        // VR-only: intentionally left empty for compatibility with old button wiring
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        paused = false;
        SceneManager.LoadScene(0);
    }

    public void OpenOptions()
    {
        if (!HasCorePauseReferences)
            return;

        if (optionsUI == null)
            TryAutoAssignUiReferences();

        if (optionsUI == null)
            return;

        pauseMenuUI.SetActive(false);
        optionsUI.SetActive(true);
    }

    public void BackToPause()
    {
        if (!HasCorePauseReferences)
            return;

        if (optionsUI != null)
            optionsUI.SetActive(false);

        pauseMenuUI.SetActive(true);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        paused = false;
        Application.Quit();
    }

    private bool WasPausePressedThisFrame()
    {
        InputDevice device = GetDevice(pauseHand);

        bool primaryButton = false;
        bool secondaryButton = false;
        bool menuButton = false;

        if (device.isValid)
        {
            if (usePrimaryButtonForPause)
                device.TryGetFeatureValue(CommonUsages.primaryButton, out primaryButton);

            if (useSecondaryButtonForPause)
                device.TryGetFeatureValue(CommonUsages.secondaryButton, out secondaryButton);

            if (useMenuButtonForPause)
                device.TryGetFeatureValue(CommonUsages.menuButton, out menuButton);
        }

        bool pressedThisFrame =
            (usePrimaryButtonForPause && primaryButton && !lastPrimaryButtonState) ||
            (useSecondaryButtonForPause && secondaryButton && !lastSecondaryButtonState) ||
            (useMenuButtonForPause && menuButton && !lastMenuButtonState);

        lastPrimaryButtonState = primaryButton;
        lastSecondaryButtonState = secondaryButton;
        lastMenuButtonState = menuButton;

        return pressedThisFrame;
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

    private void StyleSection(GameObject section)
    {
        if (section == null)
            return;

        Image sectionImage = section.GetComponent<Image>();
        if (sectionImage != null)
            UiTheme.StylePanel(sectionImage);

        Button[] buttons = section.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            if (button == null)
                continue;

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            string labelText = label != null ? label.text : button.name;
            UiTheme.StyleButton(button, labelText);
        }
    }

    private void TryAutoAssignUiReferences()
    {
        if (pauseMenuUI == null)
        {
            pauseMenuUI = GameObject.Find("Pause Menu");
            if (pauseMenuUI == null) pauseMenuUI = GameObject.Find("PauseMenu");
            if (pauseMenuUI == null) pauseMenuUI = GameObject.Find("Pause Menu UI");
            if (pauseMenuUI == null) pauseMenuUI = GameObject.Find("PauseMenuUI");
            if (pauseMenuUI == null) pauseMenuUI = GameObject.Find("PausePanel");
            if (pauseMenuUI == null) pauseMenuUI = GameObject.Find("Menu");
            if (pauseMenuUI != null) LogVerbose("Found pauseMenuUI: " + pauseMenuUI.name);
        }

        if (optionsUI == null)
        {
            optionsUI = GameObject.Find("Options Menu");
            if (optionsUI == null) optionsUI = GameObject.Find("Options");
            if (optionsUI == null) optionsUI = GameObject.Find("Options UI");
            if (optionsUI == null) optionsUI = GameObject.Find("OptionsUI");
            if (optionsUI == null) optionsUI = GameObject.Find("OptionsPanel");
            if (optionsUI != null) LogVerbose("Found optionsUI: " + optionsUI.name);
        }

        if (gameUI == null)
        {
            gameUI = GameObject.Find("Game UI");
            if (gameUI == null) gameUI = GameObject.Find("MissionHUD");
            if (gameUI == null) gameUI = GameObject.Find("GameUI");
            if (gameUI == null) gameUI = GameObject.Find("HUD");
            if (gameUI == null) gameUI = GameObject.Find("GameHUD");
            if (gameUI != null) LogVerbose("Found gameUI: " + gameUI.name);
        }
    }

    private void RefreshReferencesAndBindings()
    {
        TryAutoAssignUiReferences();

        if (!HasCorePauseReferences)
        {
            buttonsBound = false;
            return;
        }

        StyleSection(pauseMenuUI);
        StyleSection(optionsUI);
        BindSectionButtons(pauseMenuUI);
        BindSectionButtons(optionsUI);

        if (optionsUI != null && !paused)
            optionsUI.SetActive(false);

        if (pauseMenuUI != null && !paused)
            pauseMenuUI.SetActive(false);

        buttonsBound = true;
    }

    private void BindSectionButtons(GameObject section)
    {
        if (section == null)
            return;

        Button[] buttons = section.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            if (button == null)
                continue;

            TMP_Text labelComponent = button.GetComponentInChildren<TMP_Text>(true);
            string buttonText = labelComponent != null ? labelComponent.text : button.name;
            string buttonKey = NormalizeLabel(buttonText);

            UnityAction action = ResolveButtonAction(buttonKey);
            if (action == null)
                action = ResolveButtonAction(NormalizeLabel(button.name));

            if (action == null || autoBoundButtons.Contains(button))
                continue;

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
            autoBoundButtons.Add(button);
            LogVerbose("Bound button '" + buttonText + "' to action");
        }
    }

    private void LogVerbose(string message)
    {
        if (verboseLogs)
            Debug.Log("[PauseMenu] " + message);
    }

    private UnityAction ResolveButtonAction(string key)
    {
        if (string.IsNullOrEmpty(key))
            return null;

        if (key.Contains("quit") || key.Contains("exit") || key.Contains("close"))
            return QuitGame;

        if (key.Contains("home") || (key.Contains("main") && key.Contains("menu")) || key.Contains("mainmenu"))
            return MainMenu;

        if ((key.Contains("back") && (key.Contains("menu") || key.Contains("pause") || key.Contains("option"))) || key == "back")
            return BackToPause;

        if (key.Contains("option") || key.Contains("setting") || key.Contains("config") || key.Contains("preferences") || key.Contains("control"))
            return OpenOptions;

        if (key.Contains("resume") || key.Contains("continue") || key.Contains("play") || key.Contains("unpause") || key.Contains("start") || key == "play" || key.Contains("begin"))
            return Resume;

        return null;
    }

    private string NormalizeLabel(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value.ToLowerInvariant().Replace(" ", string.Empty);
    }
}