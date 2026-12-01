using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class RoundEffectView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image logoImage;
    public TMP_Text descriptionText;
    public GameObject descriptionPanel;


    public void SetData(RoundEffectData data)
    {
        if (data == null)
        {
            gameObject.SetActive(false);
            return;
        }

        logoImage.sprite = data.logo;
        descriptionText.text = data.description;
        descriptionPanel.SetActive(false);
        gameObject.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        descriptionPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        descriptionPanel.SetActive(false);
    }
}