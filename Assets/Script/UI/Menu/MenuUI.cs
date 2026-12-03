using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// [Jinyang.Li] Shared runtime UI helpers for the home page, settings popup and
// curse intro. All layout uses unscaled time so it also works while paused.
public static class MenuUI
{
    private static readonly Dictionary<Texture2D, Sprite> TextureSprites = new();
    private static Font menuFont;
    private static Sprite circleSprite;

    public static Font Font
    {
        get
        {
            if (menuFont != null) return menuFont;
            menuFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (menuFont == null)
                menuFont = UnityEngine.Font.CreateDynamicFontFromOSFont(
                    new[] { "Georgia", "Arial" }, 48);
            return menuFont;
        }
    }

    public static Sprite FullTextureSprite(Texture2D texture)
    {
        if (texture == null) return null;
        if (TextureSprites.TryGetValue(texture, out Sprite sprite) && sprite != null)
            return sprite;

        sprite = Sprite.Create(texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        sprite.name = texture.name + " Full";
        TextureSprites[texture] = sprite;
        return sprite;
    }

    public static Sprite SoftCircleSprite()
    {
        if (circleSprite != null) return circleSprite;

        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Menu Soft Gold Particle",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size * 2f - 1f;
                float ny = (y + 0.5f) / size * 2f - 1f;
                float radius = Mathf.Sqrt(nx * nx + ny * ny);
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - radius), 2.1f);
                pixels[y * size + x] = new Color32(255, 238, 190,
                    (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f), 100f);
        return circleSprite;
    }

    public static Canvas CreateCanvas(string name, int sortingOrder)
    {
        EnsureEventSystem();
        GameObject root = new GameObject(name, typeof(RectTransform));
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        InputSystemUIInputModule module =
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
    }

    public static RectTransform CreateRect(string name, Transform parent,
        Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    public static RectTransform Stretch(string name, Transform parent)
    {
        RectTransform rect = CreateRect(name, parent, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static Image CreateImage(string name, Transform parent, Vector2 anchor,
        Vector2 position, Vector2 size, Sprite sprite, Color color)
    {
        RectTransform rect = CreateRect(name, parent, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static RawImage CreateRawImage(string name, Transform parent,
        Vector2 anchor, Vector2 position, Vector2 size, Texture texture, Color color)
    {
        RectTransform rect = CreateRect(name, parent, anchor, position, size);
        RawImage image = rect.gameObject.AddComponent<RawImage>();
        image.texture = texture;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static Text CreateText(string name, Transform parent, string value,
        float fontSize, Color color, Vector2 anchor, Vector2 position, Vector2 size)
    {
        RectTransform rect = CreateRect(name, parent, anchor, position, size);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = Font;
        text.text = value;
        text.fontSize = Mathf.RoundToInt(fontSize);
        text.fontStyle = UnityEngine.FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    public static Button CreateButton(string name, Transform parent, string label,
        Vector2 position, Vector2 size, Texture2D texture,
        UnityEngine.Events.UnityAction click)
    {
        RectTransform rect = CreateRect(name, parent, new Vector2(0.5f, 0.5f),
            position, size);
        Image background = rect.gameObject.AddComponent<Image>();
        background.sprite = FullTextureSprite(texture);
        background.color = Color.white;
        background.preserveAspect = true;

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.91f, 0.76f, 1f);
        colors.pressedColor = new Color(0.82f, 0.68f, 0.52f, 1f);
        colors.disabledColor = new Color(0.62f, 0.62f, 0.62f, 0.88f);
        colors.colorMultiplier = 1f;
        button.colors = colors;
        if (click != null) button.onClick.AddListener(click);

        Text text = CreateText("Label", rect, label, 32f,
            new Color(0.22f, 0.08f, 0.045f), new Vector2(0.5f, 0.5f),
            Vector2.zero, size * 0.86f);
        text.raycastTarget = false;
        return button;
    }

    public static Button CreateRawButton(string name, Transform parent, string label,
        Vector2 position, Vector2 size, Texture2D texture,
        UnityEngine.Events.UnityAction click)
    {
        RectTransform rect = CreateRect(name, parent, new Vector2(0.5f, 0.5f),
            position, size);
        RawImage background = rect.gameObject.AddComponent<RawImage>();
        background.texture = texture;
        background.color = Color.white;

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.91f, 0.76f, 1f);
        colors.pressedColor = new Color(0.82f, 0.68f, 0.52f, 1f);
        colors.disabledColor = new Color(0.62f, 0.62f, 0.62f, 0.88f);
        colors.colorMultiplier = 1f;
        button.colors = colors;
        if (click != null) button.onClick.AddListener(click);

        Text text = CreateText("Label", rect, label, 32f,
            new Color(0.22f, 0.08f, 0.045f), new Vector2(0.5f, 0.5f),
            Vector2.zero, size * 0.86f);
        text.raycastTarget = false;
        return button;
    }

    public static Slider CreateVolumeSlider(string name, Transform parent,
        Vector2 position, Vector2 size)
    {
        RectTransform root = CreateRect(name, parent, new Vector2(0.5f, 0.5f),
            position, size);

        RectTransform backgroundRect = CreateRect("Background", root,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 22f));
        backgroundRect.anchorMin = new Vector2(0f, 0.5f);
        backgroundRect.anchorMax = new Vector2(1f, 0.5f);
        backgroundRect.offsetMin = new Vector2(0f, -11f);
        backgroundRect.offsetMax = new Vector2(0f, 11f);
        Image background = backgroundRect.gameObject.AddComponent<Image>();
        background.color = new Color(0.16f, 0.09f, 0.055f, 0.72f);

        RectTransform fillArea = Stretch("Fill Area", root);
        fillArea.offsetMin = new Vector2(8f, 0f);
        fillArea.offsetMax = new Vector2(-8f, 0f);
        RectTransform fillRect = Stretch("Fill", fillArea);
        Image fill = fillRect.gameObject.AddComponent<Image>();
        fill.color = new Color(0.72f, 0.46f, 0.16f, 0.95f);

        RectTransform handleArea = Stretch("Handle Slide Area", root);
        handleArea.offsetMin = new Vector2(10f, 0f);
        handleArea.offsetMax = new Vector2(-10f, 0f);
        RectTransform handle = CreateRect("Handle", handleArea,
            new Vector2(0f, 0.5f), Vector2.zero, new Vector2(34f, 34f));
        Image handleImage = handle.gameObject.AddComponent<Image>();
        handleImage.color = new Color(1f, 0.82f, 0.5f, 1f);

        Slider slider = root.gameObject.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.fillRect = fillRect;
        slider.handleRect = handle;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }
}
