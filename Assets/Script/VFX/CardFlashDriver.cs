using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// [Jinyang.Li] Material-driven flash for a passive card's skill trigger.
// The card's own image blends from its base colour to the flash colour through the
// material, so the artwork stays visible and nothing is drawn over it.
[DisallowMultipleComponent]
public class CardFlashDriver : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");
    private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

    private Image target;
    private Material instance;
    private Coroutine routine;

    public void Play(Image image, Color flashColour, float duration)
    {
        if (image == null || !isActiveAndEnabled) return;
        if (!EnsureMaterial(image)) return;

        instance.SetColor(BaseColorId, Color.white);
        instance.SetColor(FlashColorId, flashColour);

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Animate(Mathf.Max(0.05f, duration)));
    }

    private bool EnsureMaterial(Image image)
    {
        if (instance != null && target == image) return true;

        Shader shader = Shader.Find("Custom/CardSkillFlash");
        if (shader == null) return false;

        instance = new Material(shader);
        instance.name = "Card Skill Flash (Instance)";
        target = image;
        target.material = instance;
        return true;
    }

    private IEnumerator Animate(float duration)
    {
        float rise = duration * 0.28f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float amount = elapsed < rise
                ? Mathf.Lerp(0f, 1f, elapsed / rise)
                : Mathf.SmoothStep(1f, 0f, (elapsed - rise) / (duration - rise));
            instance.SetFloat(FlashAmountId, amount);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        instance.SetFloat(FlashAmountId, 0f);
        routine = null;
    }

    private void OnDestroy()
    {
        if (instance != null) Destroy(instance);
    }
}
