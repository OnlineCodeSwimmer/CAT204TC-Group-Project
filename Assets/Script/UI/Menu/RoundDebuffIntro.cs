using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// [Jinyang.Li] Pre-round curse presentation. It displays the active round's
// RoundEffectData over the shop, pauses gameplay, scatters gold particles and
// plays one synthesized low bell before returning control.
public class RoundDebuffIntro : MonoBehaviour
{
    public static bool IsPlaying { get; private set; }
    private static RoundDebuffIntro activeIntro;

    private Canvas canvas;
    private CanvasGroup mainGroup;
    private RectTransform cardRect;
    private Image cardImage;
    private RoundEffectData data;
    private int round;
    private Action completed;
    private float startedAt;
    private bool finished;

    public static bool Show(RoundEffectData effect, int roundNumber, Action onCompleted)
    {
        if (effect == null)
        {
            onCompleted?.Invoke();
            return false;
        }
        if (IsPlaying) return false;

        GameObject root = new GameObject("Round Debuff Intro");
        RoundDebuffIntro intro = root.AddComponent<RoundDebuffIntro>();
        intro.data = effect;
        intro.round = roundNumber;
        intro.completed = onCompleted;
        IsPlaying = true;
        activeIntro = intro;
        intro.Build();
        intro.startedAt = Time.unscaledTime;
        intro.StartCoroutine(intro.Play());
        return true;
    }

    public static void ForceStop()
    {
        if (activeIntro != null)
            activeIntro.Finish();
    }

    private void Update()
    {
        if (!finished && IsPlaying && Time.unscaledTime - startedAt > 4.5f)
            Finish();
    }

    private void Build()
    {
        MenuAssetLibrary assets = MenuAssetLibrary.Load();
        canvas = MenuUI.CreateCanvas("Debuff Canvas", 7000);
        RectTransform root = (RectTransform)canvas.transform;

        Image backdrop = MenuUI.CreateImage("Curse Backdrop", root,
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            null, new Color(0.01f, 0.005f, 0.004f, 0.52f));
        RectTransform backdropRect = backdrop.rectTransform;
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
        backdrop.raycastTarget = true;

        RectTransform particleRoot = MenuUI.CreateRect("Gold Curse Particles",
            root, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        CreateGoldParticles(particleRoot);

        RectTransform content = MenuUI.CreateRect("Curse Content", root,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 55f),
            new Vector2(1100f, 980f));
        mainGroup = content.gameObject.AddComponent<CanvasGroup>();
        mainGroup.alpha = 0f;

        Image cardGlow = MenuUI.CreateImage("Curse Card Glow", content,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 70f),
            new Vector2(720f, 880f), MenuUI.SoftCircleSprite(),
            new Color(1f, 0.72f, 0.28f, 0.34f));
        cardGlow.raycastTarget = false;

        Sprite cardSprite = assets != null && assets.debuffCards.Length > 0
            ? assets.debuffCards[UnityEngine.Random.Range(0, assets.debuffCards.Length)]
            : null;
        cardImage = MenuUI.CreateImage("Giant Black Tarot", content,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 70f),
            new Vector2(440f, 650f), cardSprite, Color.white);
        cardImage.preserveAspect = true;
        cardRect = cardImage.rectTransform;
        Outline cardOutline = cardImage.gameObject.AddComponent<Outline>();
        cardOutline.effectColor = new Color(1f, 0.72f, 0.22f, 0.95f);
        cardOutline.effectDistance = new Vector2(5f, -5f);
        cardOutline.useGraphicAlpha = true;

        MenuUI.CreateImage("Curse Text Backing", content,
            new Vector2(0.5f, 0.5f), new Vector2(0f, -347f),
            new Vector2(1020f, 164f), null,
            new Color(0.86f, 0.77f, 0.61f, 0.78f));

        MenuUI.CreateText("Round Label", content, "ROUND " + round + " CURSE",
            24f, new Color(0.42f, 0.24f, 0.1f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -286f), new Vector2(850f, 40f));
        MenuUI.CreateText("Curse Description", content, data.description,
            28f, Color.black, new Vector2(0.5f, 0.5f),
            new Vector2(0f, -356f), new Vector2(900f, 120f));
    }

    private void CreateGoldParticles(RectTransform parent)
    {
        const int count = 180;
        RectTransform[] particles = new RectTransform[count];
        Image[] images = new Image[count];
        Vector2[] directions = new Vector2[count];
        float[] speeds = new float[count];
        float[] delays = new float[count];
        Color[] colors = new Color[count];

        for (int i = 0; i < count; i++)
        {
            float angle = i / (float)count * Mathf.PI * 2f +
                          UnityEngine.Random.Range(-0.1f, 0.1f);
            directions[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            speeds[i] = UnityEngine.Random.Range(280f, 530f);
            delays[i] = UnityEngine.Random.Range(0f, 1.12f);
            float size = UnityEngine.Random.Range(20f, 48f);
            particles[i] = MenuUI.CreateRect("Gold Mote", parent,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * size);
            images[i] = particles[i].gameObject.AddComponent<Image>();
            images[i].sprite = MenuUI.SoftCircleSprite();
            colors[i] = Color.Lerp(new Color(1f, 1f, 0.95f),
                new Color(1f, 0.88f, 0.52f), UnityEngine.Random.value);
            images[i].color = new Color(colors[i].r, colors[i].g, colors[i].b, 0f);
            images[i].raycastTarget = false;
        }

        StartCoroutine(AnimateGoldParticles(particles, images, directions,
            speeds, delays, colors));
    }

    private IEnumerator AnimateGoldParticles(RectTransform[] particles, Image[] images,
        Vector2[] directions, float[] speeds, float[] delays, Color[] colors)
    {
        const float duration = 2.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            for (int i = 0; i < particles.Length; i++)
            {
                if (particles[i] == null) continue;
                float local = Mathf.Clamp01((elapsed - delays[i]) /
                                            Mathf.Max(0.1f, duration - delays[i]));
                particles[i].anchoredPosition = directions[i] * speeds[i] * local;
                float alpha = Mathf.Sin(local * Mathf.PI) * 0.95f;
                images[i].color = new Color(colors[i].r, colors[i].g,
                    colors[i].b, alpha);
                particles[i].localScale = Vector3.one *
                    Mathf.Lerp(1f, 0.68f, local);
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private IEnumerator Play()
    {
        PlayBell();
        cardRect.localScale = Vector3.one * 0.22f;
        cardRect.localRotation = Quaternion.identity;

        const float appearDuration = 0.46f;
        float elapsed = 0f;
        while (elapsed < appearDuration)
        {
            float t = Mathf.Clamp01(elapsed / appearDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            mainGroup.alpha = eased;
            cardRect.localScale = Vector3.one * Mathf.Lerp(0.22f, 1.06f, eased);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        mainGroup.alpha = 1f;
        cardRect.localScale = Vector3.one;
        yield return new WaitForSecondsRealtime(0.5f);

        const float dissolveDuration = 0.78f;
        elapsed = 0f;
        while (elapsed < dissolveDuration)
        {
            float t = Mathf.Clamp01(elapsed / dissolveDuration);
            float eased = t * t * (3f - 2f * t);
            cardRect.localRotation = Quaternion.Euler(0f, eased * 360f, 0f);
            cardRect.localScale = Vector3.one * Mathf.Lerp(1f, 0.52f, eased);
            mainGroup.alpha = 1f - eased;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        // Keep the curse backdrop and gold trail visible while the long bell
        // settles. Everything still runs at Time.timeScale = 0.
        yield return new WaitForSecondsRealtime(0.62f);
        Finish();
    }

    private void PlayBell()
    {
        MenuAssetLibrary assets = MenuAssetLibrary.Load();
        AudioClip clip = assets != null ? assets.curseBell : null;
        if (clip == null)
        {
            const int sampleRate = 44100;
            const float duration = 2.4f;
            int sampleCount = Mathf.RoundToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)sampleRate;
                float envelope = Mathf.Exp(-1.65f * time) *
                                 Mathf.Clamp01(time / 0.018f) *
                                 Mathf.Clamp01((duration - time) / 0.28f);
                float low = Mathf.Sin(2f * Mathf.PI * 86f * time) * 0.62f;
                float middle = Mathf.Sin(2f * Mathf.PI * 129f * time) * 0.24f;
                float strike = Mathf.Sin(2f * Mathf.PI * 52f * time) *
                               Mathf.Exp(-5.5f * time) * 0.38f;
                samples[i] = Mathf.Clamp((low + middle) * envelope + strike,
                    -1f, 1f) * 0.9f;
            }
            clip = AudioClip.Create("Low Curse Bell Fallback", sampleCount, 1,
                sampleRate, false);
            clip.SetData(samples, 0);
        }

        // [Jinyang.Li] The song is allowed to finish even when the visual overlay
        // disappears, so it lives on its own short-lived object.
        GameObject player = new GameObject("Curse Bell Audio");
        AudioSource source = player.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.ignoreListenerPause = true;
        source.spatialBlend = 0f;
        source.volume = 1f;
        source.clip = clip;
        source.Play();
        Destroy(player, clip.length + 0.1f);
    }

    private void Finish()
    {
        if (finished) return;
        finished = true;
        IsPlaying = false;
        if (activeIntro == this) activeIntro = null;

        if (canvas != null)
        {
            canvas.gameObject.SetActive(false);
            Destroy(canvas.gameObject);
            canvas = null;
        }

        Action callback = completed;
        completed = null;
        callback?.Invoke();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        IsPlaying = false;
        if (activeIntro == this) activeIntro = null;
        if (canvas != null)
        {
            Destroy(canvas.gameObject);
            canvas = null;
        }
    }
}
