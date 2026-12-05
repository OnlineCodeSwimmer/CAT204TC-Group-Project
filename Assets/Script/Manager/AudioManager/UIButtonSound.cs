using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioClip hoverSound; // 鼠标悬停音效（可选）
    public AudioClip clickSound; // 鼠标点击音效

    // 鼠标移入按钮时自动触发
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound != null)
            AudioManager.instance.PlayGlobalSFX(hoverSound);
    }

    // 鼠标点击按钮时自动触发
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null)
            AudioManager.instance.PlayGlobalSFX(clickSound);
    }
}