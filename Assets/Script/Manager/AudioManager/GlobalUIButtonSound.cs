using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GlobalUIButtonSound : MonoBehaviour
{
    public AudioClip defaultHoverSound; // Added by Yixiao Tian: Default hover sound effect for all buttons.
    public AudioClip defaultClickSound; // Added by Yixiao Tian: Default click sound effect for all buttons.

    private Button lastHoveredButton;
    private readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    private void Update()
    {
        if (EventSystem.current == null || AudioManager.instance == null) return;

        Vector2 pointerPos = GetPointerPosition();
        bool isClickDown = GetPointerDown();

        Button currentButton = GetHoveredButton(pointerPos);

        // Added by Yixiao Tian: Detect when the pointer moves onto a different button.
        if (currentButton != lastHoveredButton)
        {
            if (currentButton != null && !HasCustomSound(currentButton))
            {
                AudioManager.instance.PlayGlobalSFX(defaultHoverSound);
            }
            lastHoveredButton = currentButton;
        }

        // Added by Yixiao Tian: Detect a left mouse button click on the hovered button.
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
            // Added by Yixiao Tian: Check whether the topmost UI hit belongs to an interactable button.
            Button btn = raycastResults[0].gameObject.GetComponentInParent<Button>();
            if (btn != null && btn.interactable)
            {
                return btn;
            }
        }
        return null;
    }

    // Added by Yixiao Tian: Skip the default sound for buttons with UIButtonSound to avoid overlapping audio.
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