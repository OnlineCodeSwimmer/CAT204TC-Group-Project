using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// [Jinyang.Li] Settings popup shared by HomeScene and gameplay. The home version
// keeps its Canvas in the scene hierarchy, disabled by default for manual layout
// editing. Runtime only binds controls and toggles that Canvas.
[ExecuteAlways]
public class GameSettingsMenu : MonoBehaviour
{
    private const string HomeSceneName = "HomeScene";
    private const string VolumeKey = "MasterVolume.v2";
    private const float DefaultVolume = 0.8f;

    public static GameSettingsMenu Instance { get; private set; }

    [SerializeField] private Canvas settingsCanvas;
    private Slider volumeSlider;
    private Text volumeValue;
    private Text resumeLabel;
    private Text homeButtonLabel;
    private Button homeButton;
    private InputAction pauseAction;
    private bool open;
    private bool isHome;
    private float previousTimeScale = 1f;
    private Action closeCallback;
    private int lastEscapeHandledFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureAfterSceneLoad()
    {
        Ensure();
    }

    public static GameSettingsMenu Ensure()
    {
        if (Instance != null) return Instance;

        GameSettingsMenu existing =
            UnityEngine.Object.FindAnyObjectByType<GameSettingsMenu>(
                FindObjectsInactive.Include);
        if (existing != null) return existing;

        GameObject root = new GameObject("Settings Menu");
        return root.AddComponent<GameSettingsMenu>();
    }

    private void Awake()
    {
        if (!Application.isPlaying) return;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        isHome = SceneManager.GetActiveScene().name == HomeSceneName;
        Debug.Log($"[Jinyang.Li][PauseMenu] Settings menu created. scene={gameObject.scene.name}, home={isHome}");
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
        EnsureSettingsCanvas();
        BuildUiIfMissing();
        BindControls();
        settingsCanvas.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (Application.isPlaying)
            EnsurePauseInput();
#if UNITY_EDITOR
        if (!Application.isPlaying)
            UnityEditor.EditorApplication.delayCall += BuildEditorLayout;
#endif
    }

    // [Jinyang.Li] Can be called by a scene-level manager to guarantee that the
    // Escape action exists even if this persistent object was created late.
    public void EnsurePauseInput()
    {
        if (!Application.isPlaying || pauseAction != null) return;

        pauseAction = new InputAction("Pause Menu", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.performed += OnPausePressed;
        pauseAction.Enable();
        Debug.Log("[Jinyang.Li][PauseMenu] Escape action enabled.");
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePressed;
            pauseAction.Disable();
            pauseAction.Dispose();
            pauseAction = null;
        }
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= BuildEditorLayout;
#endif
    }

#if UNITY_EDITOR
    private void BuildEditorLayout()
    {
        if (this == null || Application.isPlaying) return;
        EnsureSettingsCanvas();
        BuildUiIfMissing();
        if (settingsCanvas != null)
            settingsCanvas.gameObject.SetActive(false);
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }
#endif

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        HandleEscape("InputAction");
    }

    private void Update()
    {
        if (Application.isPlaying && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
            HandleEscape("Keyboard.current fallback");
    }

    private void HandleEscape(string source)
    {
        if (!Application.isPlaying || RoundDebuffIntro.IsPlaying) return;
        if (lastEscapeHandledFrame == Time.frameCount) return;
        lastEscapeHandledFrame = Time.frameCount;

        Debug.Log($"[Jinyang.Li][PauseMenu] Escape detected via {source}. " +
                  $"open={open}, timeScale={Time.timeScale:0.##}");

        if (open) Close();
        else Open(SceneManager.GetActiveScene().name == HomeSceneName, null);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (Application.isPlaying && !isHome && previousTimeScale > 0f)
            Time.timeScale = previousTimeScale;
    }

    public void Open(bool fromHome, Action onClosed)
    {
        if (!Application.isPlaying || open) return;
        EnsureSettingsCanvas();
        BuildUiIfMissing();
        BindControls();
        if (settingsCanvas == null)
        {
            Debug.LogError("[Jinyang.Li][PauseMenu] Cannot open: settings Canvas is missing.");
            return;
        }

        isHome = fromHome;
        open = true;
        closeCallback = onClosed;

        if (!isHome)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }

        SetHomeButtonAvailable(!isHome);
        resumeLabel.text = isHome ? "CLOSE" : "RESUME";
        volumeSlider.SetValueWithoutNotify(AudioListener.volume);
        UpdateVolumeLabel(AudioListener.volume);
        MenuUI.EnsureEventSystem();
        settingsCanvas.gameObject.SetActive(true);
        settingsCanvas.transform.SetAsLastSibling();
        Debug.Log($"[Jinyang.Li][PauseMenu] Menu opened. canvasActive=" +
                  $"{settingsCanvas.gameObject.activeInHierarchy}, timeScale={Time.timeScale:0.##}");
    }

    public void Close()
    {
        if (!open) return;
        open = false;
        settingsCanvas.gameObject.SetActive(false);
        if (!isHome)
            Time.timeScale = previousTimeScale;

        Action callback = closeCallback;
        closeCallback = null;
        callback?.Invoke();
    }

    private void EnsureSettingsCanvas()
    {
        if (settingsCanvas != null) return;

        Transform existing = transform.Find("Settings Canvas");
        if (existing != null)
            settingsCanvas = existing.GetComponent<Canvas>();
        if (settingsCanvas == null)
        {
            settingsCanvas = MenuUI.CreateCanvas("Settings Canvas", 9000);
            settingsCanvas.transform.SetParent(transform, false);
        }
    }

    private void BuildUiIfMissing()
    {
        MenuAssetLibrary assets = MenuAssetLibrary.Load();
        RectTransform root = (RectTransform)settingsCanvas.transform;
        if (root.Find("Settings Scroll") != null) return;

        Image backdrop = MenuUI.CreateImage("Backdrop", root,
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            null, new Color(0.025f, 0.017f, 0.015f, 0.82f));
        RectTransform backdropRect = backdrop.rectTransform;
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
        backdrop.raycastTarget = true;

        RectTransform scroll = MenuUI.CreateRect("Settings Scroll", root,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1050f, 730f));
        RawImage scrollImage = scroll.gameObject.AddComponent<RawImage>();
        scrollImage.texture = assets != null ? assets.settingsScrollTexture : null;
        scrollImage.color = Color.white;
        scrollImage.raycastTarget = false;

        MenuUI.CreateText("Title", scroll, "SETTINGS", 58f,
            new Color(0.24f, 0.095f, 0.055f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 228f), new Vector2(760f, 90f));
        MenuUI.CreateText("Volume Label", scroll, "MASTER VOLUME",
            25f, new Color(0.29f, 0.16f, 0.09f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 125f), new Vector2(500f, 42f));

        MenuUI.CreateVolumeSlider("Volume", scroll,
            new Vector2(0f, 73f), new Vector2(620f, 46f));
        MenuUI.CreateText("Volume Value", scroll, "80%",
            24f, new Color(0.29f, 0.16f, 0.09f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 24f), new Vector2(180f, 38f));

        MenuUI.CreateRawButton("Resume", scroll, "RESUME",
            new Vector2(-225f, -82f), new Vector2(380f, 112f),
            assets != null ? assets.buttonTexture : null, null);
        MenuUI.CreateRawButton("Home", scroll, "MAIN MENU",
            new Vector2(225f, -82f), new Vector2(380f, 112f),
            assets != null ? assets.buttonTexture : null, null);
        MenuUI.CreateRawButton("Quit", scroll, "QUIT GAME",
            new Vector2(0f, -218f), new Vector2(430f, 124f),
            assets != null ? assets.buttonTexture : null, null);
    }

    private void BindControls()
    {
        RectTransform root = (RectTransform)settingsCanvas.transform;
        Transform scroll = root.Find("Settings Scroll");
        if (scroll == null) return;

        volumeSlider = scroll.Find("Volume")?.GetComponent<Slider>();
        volumeValue = scroll.Find("Volume Value")?.GetComponent<Text>();
        Text resumeText = scroll.Find("Resume")?.GetComponentInChildren<Text>();
        resumeLabel = resumeText;
        Button resume = scroll.Find("Resume")?.GetComponent<Button>();
        homeButton = scroll.Find("Home")?.GetComponent<Button>();
        homeButtonLabel = homeButton != null
            ? homeButton.GetComponentInChildren<Text>()
            : null;
        Button quit = scroll.Find("Quit")?.GetComponent<Button>();

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
        Bind(resume, Close);
        Bind(homeButton, ReturnToHome);
        Bind(quit, QuitGame);

        float initialVolume = PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
        AudioListener.volume = Mathf.Clamp01(initialVolume);
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(AudioListener.volume);
        UpdateVolumeLabel(AudioListener.volume);
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private void SetHomeButtonAvailable(bool available)
    {
        if (homeButton == null) return;
        homeButton.gameObject.SetActive(true);
        homeButton.interactable = available;
        homeButton.targetGraphic.color = available
            ? Color.white
            : new Color(0.7f, 0.7f, 0.7f, 1f);
        if (homeButtonLabel != null)
        {
            homeButtonLabel.color = available
                ? new Color(0.22f, 0.08f, 0.045f)
                : new Color(0.32f, 0.32f, 0.32f, 0.9f);
        }
    }

    private void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        PlayerPrefs.Save();
        UpdateVolumeLabel(AudioListener.volume);
    }

    private void UpdateVolumeLabel(float value)
    {
        if (volumeValue != null)
            volumeValue.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    private void ReturnToHome()
    {
        // The settings object survives scene changes, so close its Canvas before
        // loading the title screen or the scroll remains visible over HomeScene.
        if (open) Close();
        else if (settingsCanvas != null) settingsCanvas.gameObject.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(HomeSceneName);
    }

    private static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
