using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GlobalUIButtonSound : MonoBehaviour
{
    public AudioClip defaultHoverSound; // 全局默认悬停音效
    public AudioClip defaultClickSound; // 全局默认点击音效

    private Button lastHoveredButton;
    private readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    private void Update()
    {
        if (EventSystem.current == null || AudioManager.instance == null) return;

        Vector2 pointerPos = GetPointerPosition();
        bool isClickDown = GetPointerDown();

        Button currentButton = GetHoveredButton(pointerPos);

        // 1. 检测鼠标悬停到新按钮
        if (currentButton != lastHoveredButton)
        {
            if (currentButton != null && !HasCustomSound(currentButton))
            {
                AudioManager.instance.PlayGlobalSFX(defaultHoverSound);
            }
            lastHoveredButton = currentButton;
        }

        // 2. 检测鼠标左键点击按钮
        if (isClickDown && currentButton != null && !HasCustomSound(currentButton))
        {
            AudioManager.instance.PlayGlobalSFX(defaultClickSound);
        }
    }

    private Button GetHoveredButton(Vector2 screenPos)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPos
        };

        raycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, raycastResults);

        if (raycastResults.Count > 0)
        {
            // 检测鼠标最顶层命中的 UI 是否属于某个可交互的 Button
            Button btn = raycastResults[0].gameObject.GetComponentInParent<Button>();
            if (btn != null && btn.interactable)
            {
                return btn;
            }
        }
        return null;
    }

    // 如果某个按钮单独挂了 UIButtonSound，则跳过全局默认音效，避免声音重叠
    private bool HasCustomSound(Button btn)
    {
        return btn.GetComponent<UIButtonSound>() != null;
    }

    private Vector2 GetPointerPosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private bool GetPointerDown()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }
}