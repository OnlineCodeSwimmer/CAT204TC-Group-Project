using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PassiveCardInventory : MonoBehaviour
{
    //Singleton
    public static PassiveCardInventory instance;

    //Inventory slots setting
    [Header("Inventory Slots Setting")]
    public RectTransform[] slots;
    public int unlockedSlots = 6;

    //Prefab
    public GameObject cardPrefab;

    //Use for record purchase order of cards in inventory
    private  List<PassiveCard> purchaseOrder = new List<PassiveCard>();

    //Test
    public CardTesting cardTesting;

    private void Awake()
    {
        InitInstance();
    }




    public bool TryAddCard(PassiveCard card)
    {
        return TryAddCard(card, out _);
    }

    public bool TryAddCard(PassiveCard card, out PassiveCard inventoryCard)
    {
        inventoryCard = null;
        //If an DuplicateShopSeventhSlot card is already in inventory, another DuplicateShopSeventhSlot card cannot be added.
        bool isCapacityCard = card.data.effectType == PassiveCardData.EffectType.DuplicateShopSeventhSlot;
        bool hasCapacityCard = CountEffect(PassiveCardData.EffectType.DuplicateShopSeventhSlot) > 0;
        if (isCapacityCard && hasCapacityCard) return false;

        //Requires expansion card to add duplicate cards to inventory
        if (!hasCapacityCard)
        {
            foreach (PassiveCard ownedCard in GetComponentsInChildren<PassiveCard>(true))
            {
                if (ownedCard.data == card.data) return false;
            }
        }

        int slotCount = Mathf.Min(unlockedSlots, slots.Length);
        //If the card being added is DuplicateShopSeventhSlot, it will only be placed in the first 6 slots.
        if (isCapacityCard) 
        {
            slotCount = Mathf.Min(slotCount, 6); 
        }

        for (int i = 0; i < slotCount; i++)
        {
            if (slots[i].GetComponentInChildren<PassiveCard>(true) != null) continue;

            inventoryCard = PoolManager.instance.Get(cardPrefab).GetComponent<PassiveCard>();
            inventoryCard.isTestCard = false; //All cards entering the Inventory are regular cards
            inventoryCard.SetData(card.data);

            //PassiveCard Size Setting
            RectTransform cardRect = inventoryCard.GetComponent<RectTransform>();
            cardRect.SetParent(slots[i], false);
            cardRect.localScale = Vector3.one;
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.sizeDelta = new Vector2(138.2412f, 196.2f);

            //Record purchase order of cards in inventory
            purchaseOrder.Add(inventoryCard);

            //Apply Effect
            inventoryCard.ApplyEffect();

            //Maximum of 7 slots if have DuplicateShopSeventhSlot card
            if (isCapacityCard) UnlockSlot();

            GameManager game = GameManager.instance;
            if (game != null && game.purchaseLog != null)
            {
                PassiveCardData cardData = inventoryCard.data;
                game.purchaseLog.RecordInventoryEntry(game.currentRound, cardData.cardName, "Passive", cardData.description);
            }

            return true;
        }

        return false;
    }

    //Sell and Remove Card
    public void SellCard(PassiveCard card)
    {
        if (!InGameUIManager.instance.shop.activeInHierarchy && !InGameUIManager.instance.skillCardTest.activeInHierarchy) return;

        int sellPrice = card.GetSellPrice();
        GameFeedback.Instance?.PlaySale(card);
        RemoveOwnedCard(card);
        GameManager.instance.ChangeShopGold(sellPrice);
    }

    //Destroy the last card in the inventory
    public bool TryDestroyLastBoughtCard()
    {
        if (purchaseOrder.Count == 0) return false;

        PassiveCard card = purchaseOrder[purchaseOrder.Count - 1];
        bool changesTarget = card.data.effectType == PassiveCardData.EffectType.DoubleGoldTargetUp;
        RemoveOwnedCard(card);
        if (changesTarget) GameManager.instance.UpdateTargetScore();
        return true;
    }

    private void RemoveOwnedCard(PassiveCard card)
    {
        PassiveCardData removedData = card.data;
        Transform freedSlot = card.transform.parent;
        if (!card.IsDisabledForRound) card.RemoveEffect();
        purchaseOrder.Remove(card);
        card.RecycleCard();

        //If the DuplicateShopSeventhSlot card is sold, the card in the 7th slot will be moved to the position of the sold card
        if (removedData.effectType == PassiveCardData.EffectType.DuplicateShopSeventhSlot)
        {
            PassiveCard seventhCard = slots.Length > 6 ? slots[6].GetComponentInChildren<PassiveCard>(true) : null;
            if (seventhCard != null)
            {
                RectTransform cardRect = seventhCard.GetComponent<RectTransform>();
                cardRect.SetParent(freedSlot, false);
                cardRect.anchoredPosition = Vector2.zero;
            }

            unlockedSlots = 6;
        }

        cardTesting.RestoreCard(removedData);
    }


    public void UnlockSlot()
    {
        unlockedSlots = Mathf.Min(7, slots.Length);
    }

    //Count the number of cards in the inventory that have the same effect
    public int CountEffect(PassiveCardData.EffectType effectType)
    {
        int count = 0;
        foreach (PassiveCard card in GetComponentsInChildren<PassiveCard>(true))
        {
            if (!card.IsDisabledForRound && card.data.effectType == effectType) count++;
        }
        return count;
    }

    //Init Related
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

