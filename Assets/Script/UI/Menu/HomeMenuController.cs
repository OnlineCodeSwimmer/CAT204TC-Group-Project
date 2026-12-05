using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// [Jinyang.Li] Home-page feature. The Canvas is stored in HomeScene by default
// disabled; runtime only binds buttons, it does not rebuild the Canvas.
[ExecuteAlways]
public class HomeMenuController : MonoBehaviour
{
    private const string GameSceneName = "SampleScene";

    [SerializeField] private Canvas homeCanvas;
    private Button startButton;
    private Button continueButton;
    private Button settingsButton;
    private Button quitButton;

    private void Awake()
    {
        if (!Application.isPlaying) return;

        Time.timeScale = 1f;
        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume.v2", 0.8f);
        EnsureHomeCanvas();
        BuildHomePageIfMissing();
        RemoveLegacyContinueButton();
        BindButtons();
        homeCanvas.gameObject.SetActive(true);
        MenuUI.EnsureEventSystem();
        GameSettingsMenu.Ensure();
    }

    private void OnEnable()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            UnityEditor.EditorApplication.delayCall += BuildEditorLayout;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= BuildEditorLayout;
#endif
    }

#if UNITY_EDITOR
    private void BuildEditorLayout()
    {
        if (this == null || Application.isPlaying) return;
        EnsureHomeCanvas();
        BuildHomePageIfMissing();
        RemoveLegacyContinueButton();
        if (homeCanvas != null)
            homeCanvas.gameObject.SetActive(false);
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }
#endif

    private void EnsureHomeCanvas()
    {
        if (homeCanvas != null) return;

        Transform existing = transform.Find("Home Canvas");
        if (existing != null)
            homeCanvas = existing.GetComponent<Canvas>();
        if (homeCanvas == null)
        {
            homeCanvas = MenuUI.CreateCanvas("Home Canvas", 100);
            homeCanvas.transform.SetParent(transform, false);
        }
    }

    private void BuildHomePageIfMissing()
    {
        MenuAssetLibrary assets = MenuAssetLibrary.Load();
        RectTransform root = (RectTransform)homeCanvas.transform;
        if (root.Find("Home Background") != null) return;

        RawImage backdrop = MenuUI.CreateRawImage("Home Background", root,
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            assets != null ? assets.backgroundTexture : null, Color.white);
        RectTransform backdropRect = backdrop.rectTransform;
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;

        MenuUI.CreateRawImage("Bounce Factor Title", root,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 326f),
            new Vector2(960f, 276f),
            assets != null ? assets.titleTexture : null, Color.white);

        Texture2D buttonTexture = assets != null ? assets.buttonTexture : null;
        Vector2 buttonSize = new Vector2(560f, 166f);
        MenuUI.CreateRawButton("Start Game", root, "START GAME",
            new Vector2(-470f, 94f), buttonSize, buttonTexture, null);
        MenuUI.CreateRawButton("Settings", root, "SETTINGS",
            new Vector2(-470f, -266f), buttonSize, buttonTexture, null);
        MenuUI.CreateRawButton("Quit Game", root, "QUIT GAME",
            new Vector2(-470f, -446f), buttonSize, buttonTexture, null);
    }

    private void BindButtons()
    {
        startButton = FindButton("Start Game");
        settingsButton = FindButton("Settings");
        quitButton = FindButton("Quit Game");

        Bind(startButton, StartGame);
        Bind(settingsButton, OpenSettings);
        Bind(quitButton, QuitGame);
    }

    private Button FindButton(string objectName)
    {
        Transform child = homeCanvas.transform.Find(objectName);
        return child != null ? child.GetComponent<Button>() : null;
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private void StartGame()
    {
        SetButtonsInteractable(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneName);
    }

    private void OpenSettings()
    {
        GameSettingsMenu.Ensure().Open(true, null);
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (startButton != null) startButton.interactable = interactable;
        if (settingsButton != null) settingsButton.interactable = interactable;
        if (quitButton != null) quitButton.interactable = interactable;
    }

    // [Jinyang.Li] The project intentionally has no save system, so remove the
    // unusable Continue button both from runtime and from the editable scene.
    private void RemoveLegacyContinueButton()
    {
        if (continueButton == null && homeCanvas != null)
        {
            Transform legacy = homeCanvas.transform.Find("Continue Game");
            if (legacy != null)
                continueButton = legacy.GetComponent<Button>();
        }
        if (continueButton == null) return;

        GameObject legacyContinue = continueButton.gameObject;
        continueButton = null;
        if (Application.isPlaying)
        {
            Destroy(legacyContinue);
        }
        else
        {
#if UNITY_EDITOR
            DestroyImmediate(legacyContinue);
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        }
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
