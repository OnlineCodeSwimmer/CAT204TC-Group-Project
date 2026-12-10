using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioClip hoverSound; // Added by Yixiao Tian: Optional pointer hover sound effect.
    public AudioClip clickSound; // Added by Yixiao Tian: Button click sound effect.

    // Added by Yixiao Tian: Called when the pointer enters the button.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound != null)
            AudioManager.instance.PlayGlobalSFX(hoverSound);
    }

    // Added by Yixiao Tian: Called when the pointer clicks the button.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null)
            AudioManager.instance.PlayGlobalSFX(clickSound);
    }
}