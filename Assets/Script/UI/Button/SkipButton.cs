using UnityEngine;
using System.Collections;

public class SkipButton : MonoBehaviour
{
    //Button Component
    public RectTransform buttonRect;

    //Move Speed
    public float slideSpeed = 120f;

    //Coroutine-related  
    private Coroutine slideRoutine;


    private void Awake()
    {
        buttonRect.gameObject.SetActive(false);
    }

    private void Update()
    {
        RefreshButtonVisibility();
    }

    public void Skip()
    {
        if (!CanCheckRoundFromButton()) return;

        GameManager game = GameManager.instance;
        game.RecycleRoundPinballs();
        game.CheckRound();
    }

    private bool CanCheckRoundFromButton()
    {
        GameManager game = GameManager.instance;
        return !game.allRoundsFinished && game.score >= game.currentTargetScore && (game.pinballNumber > 0 || game.activePinballs > 0);
    }


    private void RefreshButtonVisibility()
    {
        if (CanCheckRoundFromButton())
        {
            if (!buttonRect.gameObject.activeSelf && slideRoutine == null)
                slideRoutine = StartCoroutine(SlideIn());

            return;
        }

        if (slideRoutine != null)
        {
            StopCoroutine(slideRoutine);
            slideRoutine = null;
        }

        if (buttonRect.gameObject.activeSelf) buttonRect.gameObject.SetActive(false);
    }

    private IEnumerator SlideIn()
    {
        yield return new WaitForSecondsRealtime(5f);
        buttonRect.gameObject.SetActive(true);

        while (buttonRect.anchoredPosition.x > 0f)
        {
            buttonRect.anchoredPosition = Vector2.MoveTowards(buttonRect.anchoredPosition, Vector2.zero, slideSpeed * Time.unscaledDeltaTime);
            yield return null;
        }

        slideRoutine = null;
    }
}
