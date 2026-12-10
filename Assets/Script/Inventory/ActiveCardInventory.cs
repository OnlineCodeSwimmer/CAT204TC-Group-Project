using UnityEngine;

public class ActiveCardInventory : MonoBehaviour
{
    public static ActiveCardInventory instance;

    public RectTransform[] slots = new RectTransform[2];
    public ActiveCard cardPrefab;

    private void Awake()
    {
        InitInstance();
    }



    private void Start()
    {

    }

    public bool TryAddCard(ActiveCardData cardData)
    {
        return TryAddCard(cardData, out _);
    }

    // [Jinyang.Li] Returns the destination inventory card so the purchase effect
    // can rotate into the exact occupied slot.
    public bool TryAddCard(ActiveCardData cardData, out ActiveCard inventoryCard)
    {
        inventoryCard = null;
        if (cardData == null || cardPrefab == null) return false;

        //Active cards: you can only hold one copy of the same card at a time.
        foreach (ActiveCard ownedCard in GetComponentsInChildren<ActiveCard>(true))
        {
            if (ownedCard.data == cardData) return false;
        }


        int slotCount = Mathf.Min(2, slots.Length);
        for (int i = 0; i < slotCount; i++)
        {
            RectTransform slot = slots[i];
            if (slot == null || slot.GetComponentInChildren<ActiveCard>(true) != null) continue;

            ActiveCard card = PoolManager.instance.Get(cardPrefab.gameObject).GetComponent<ActiveCard>();
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.SetParent(slot, false);
            cardRect.sizeDelta = slot.rect.size;
            cardRect.anchoredPosition3D = Vector3.zero;
            card.SetData(cardData);
            card.isTestCard = false;
            inventoryCard = card;

            GameManager game = GameManager.instance;
            if (game != null && game.purchaseLog != null)
            {
                game.purchaseLog.RecordInventoryEntry(game.currentRound, cardData.cardName, "Active", cardData.description);
            }

            return true;
        }

        return false;
    }

    //InitInstance related
    private void InitInstance()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }
}
