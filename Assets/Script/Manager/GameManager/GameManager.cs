using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    //Score Setting
    [Header("Socre Setting")]
    public float pinballScore = 20f;
    [HideInInspector] public float pinballScoreMultiplier = 1f;
    [HideInInspector] public float temporaryPinballScoreBonus; //Record temporary pinball bonus
    public int[] targetScores;


    [HideInInspector] public float currentTargetScore;
    [HideInInspector] public float score = 0f;
    // [Jinyang.Li] Exact score awarded by the most recent score-slot entry.
    [HideInInspector] public float LastPinballAward { get; private set; }

    //Pinball Setting
    [Header("Pinball Setting")]
    public SpawnPinballPoint spawnPinballPoint;
    public int pinballsPerRound = 8;
    [HideInInspector] public int activePinballs;
    private int remainingPinballs;
    private int launchedPinballsThisThrow;
    public int pinballNumber
    {
        get { return remainingPinballs; }
        set { remainingPinballs = Mathf.Min(value, GetPinballStockLimit()); }
    }

    //Throw Chance
    public int throwChancesPerRound = 3;
    [HideInInspector] public int throwChance;
    public bool hasStartedThrow;
    [HideInInspector]public int previousRoundUnusedThrows;



    //Gold Setting
    public int gold = 5;

    //Turn Varible
    [HideInInspector] public int rounds;
    [HideInInspector] public int currentRound;

    //Checking Varible
    //Effect Checking
    public bool firstPinballScored;

    //Round Checking
    public bool allRoundsFinished;
    private int completedRoundScore;

    //Round Effect Realated
    public RoundEffectData[] roundEffectPool;
    private List<RoundEffectData> remainingRoundEffects = new List<RoundEffectData>();
    private RoundEffectData currentRoundEffect;
    private RoundEffectData nextRoundEffect;
    private PassiveCard disabledPassiveCard;
    private bool firstBallScoreBlockedThisThrow;
    //Round Effect View
    public RoundEffectView roundEffectView;
    public RoundEffectView shopRoundEffectView;
    private bool roundIntroPlaying;




    //Event
    public event System.Action<ScoreSlot> PinballEnteredSlot;
    public event System.Action<Pinball, Collider2D> PinballHitPeg;
    public event ScoreCalculationInScoreSlotHandler ScoreCalculationInScoreSlot; 
    public event ScoreCalculationHandler ScoreCalculating; //Triggered upon scoring
    public event ScoreCalculationHandler PinballValueCalculating;
    public event System.Action RoundStarted;
    public event System.Action RoundEnded;
    public event System.Action<Vector3> PinballSpawned;
    public event System.Action ThrowChanceEnded;
    public event System.Action ThrowChanceStarted;
    public event GoldCalculationHandler GoldCalculating;
    public event TargetScoreCalculationHandler TargetScoreCalculating;
    public delegate void ScoreCalculationInScoreSlotHandler(ScoreSlot slot, ref float multiplier);
    public delegate void ScoreCalculationHandler(ref float amount);
    public delegate void GoldCalculationHandler(ref int amount);
    public delegate void TargetScoreCalculationHandler(ref float targetScore);

    //Test
    public RunPurchaseLog purchaseLog;


    private void Awake()
    {
        InitInstance();
        InitInAwake();
    }



    public void AddScore(ScoreSlot slot)
    {
        float multiplier = slot.multiplier;

        ScoreCalculationInScoreSlot?.Invoke(slot, ref multiplier);  //Calculate goal score

        firstPinballScored = true;

        // [Jinyang.Li] Score-slot multiplier feedback.
        if (!Mathf.Approximately(slot.multiplier, multiplier))
            GameFeedback.Instance?.Burst(CardEffectVisual.Score, slot.transform.position);


        float scoreBefore = score;

        GainScore(GetCurrentPinballScore() * multiplier, slot.transform.position);
        LastPinballAward = score - scoreBefore;
    }

    public float GetCurrentPinballScore()
    {
        float value = (pinballScore + temporaryPinballScoreBonus) * pinballScoreMultiplier;
        PinballValueCalculating?.Invoke(ref value);
        return value;
    }

    public void GainScore(float amount, Vector3? effectPosition = null)
    {
        float baseAmount = amount;
        ScoreCalculating?.Invoke(ref amount); 
        score += amount;
        // [Jinyang.Li] Show a burst when a card changes the awarded score.
        if (effectPosition.HasValue && !Mathf.Approximately(baseAmount, amount))
            GameFeedback.Instance?.Burst(CardEffectVisual.Score, effectPosition.Value);
    }



    public void AddGold(int amount, int maxGain = int.MaxValue)
    {
        GoldCalculating?.Invoke(ref amount);
        gold += Mathf.Min(amount, maxGain);
    }

    public void ChangeShopGold(int amount)
    {
        int previousGold = gold;
        // Preserve the gold bonus on sales and charge the advertised price on purchases.
        if (amount > 0) AddGold(amount);
        else gold += amount;
        // [Jinyang.Li] Gold HUD delta and UI coin burst.
        GameFeedback.Instance?.ShowGoldChange(gold - previousGold);
    }

    public void ChangeBallValue(float amount, Vector3? effectPosition = null, bool forCurrentRound = false)
    {
        if (forCurrentRound)
        {
            temporaryPinballScoreBonus += amount;
        }
        else
        {
            pinballScore += amount;
        }
        
        if (amount <= 0) return;
        // [Jinyang.Li] Ball-value HUD feedback.
        GameFeedback.Instance?.ShowBallValueChange(amount);
        if (effectPosition.HasValue)
            GameFeedback.Instance?.Burst(CardEffectVisual.BallValue, effectPosition.Value);
    }

    public void UpdateTargetScore()
    {
        currentTargetScore = targetScores[currentRound - 1];
        TargetScoreCalculating?.Invoke(ref currentTargetScore);
    }

    //Check methods
    public void CheckRound()
    {
        if (allRoundsFinished) return;

        ThrowChanceEnded?.Invoke();


        //If the target is not met but there's still a chance, add more balls and continue the current round.
        if (score < currentTargetScore && throwChance > 0)
        {
            PreparePinballsForThrow();
            hasStartedThrow = false;
            return;
        }

        RoundEnded?.Invoke(); //Notify Round End

        temporaryPinballScoreBonus = 0f;

        completedRoundScore += (int)score;
        bool cleared = score >= currentTargetScore;
        if (!cleared || currentRound >= rounds)
        {
            allRoundsFinished = true;
            ClearRoundEffect();
            UpdateRoundEffectViews(false);
            InGameUIManager.instance.ShowResults(completedRoundScore, cleared);
            return;
        }

        AddGold(6 + throwChance);
        ClearRoundEffect();
        //RoundEffect Related
        DrawRoundEffect();
        InGameUIManager.instance.OpenShop();
    }



    //Enter Next Round
    public void NextRound() //Button listening
    {
        if (!InGameUIManager.instance.shop.activeSelf || InGameUIManager.instance.IsShopTransitioning ||
            roundIntroPlaying) return;
        StartCoroutine(StartNextRoundRoutine());
    }

    // [Jinyang.Li] Pauses after Next is clicked, presents this round's actual
    // RoundEffectData, then closes the shop and resumes gameplay.
    private IEnumerator StartNextRoundRoutine()
    {
        roundIntroPlaying = true;
        //Reset when entering the next round
        currentRound++;
        ApplyRoundEffect();
        UpdateTargetScore();
        score = 0f;
        LastPinballAward = 0f;

        //Rstore Thorw Chance
        previousRoundUnusedThrows = throwChance;
        throwChance = throwChancesPerRound;
        hasStartedThrow = false;

        firstPinballScored = false; //FirstPinballTenTimes Effect

        PreparePinballsForThrow();

        if (currentRoundEffect != null)
        {
            Time.timeScale = 0f;
            RoundDebuffIntro.Show(currentRoundEffect, currentRound, null);
        }
        float introStartedAt = Time.unscaledTime;
        while (RoundDebuffIntro.IsPlaying &&
               Time.unscaledTime - introStartedAt < 5.2f)
            yield return null;
        if (RoundDebuffIntro.IsPlaying)
            RoundDebuffIntro.ForceStop();
        Time.timeScale = 1f;

        RoundStarted?.Invoke();
        InGameUIManager.instance.CloseShop();
        GameFeedback.Instance?.ShowRoundChange();
        roundIntroPlaying = false;
    }

    //Recycle Realated
    public void RecycleRoundPinballs()
    {
        foreach (Pinball pinball in FindObjectsByType<Pinball>(FindObjectsInactive.Exclude))
        {
            PoolManager.instance.Recycle(pinball.gameObject);
        }

        activePinballs = 0;
        pinballNumber = 0;
    }



    //Pinball-related methods 
    public bool TryUseBall()
    {
        if (pinballNumber <= 0 || allRoundsFinished) return false;

        pinballNumber--;
        launchedPinballsThisThrow++;
        activePinballs++;
        return true;
    }

    private void PreparePinballsForThrow()
    {
        launchedPinballsThisThrow = 0;
        pinballNumber = pinballsPerRound;
    }



    public bool CanAddPinballs(int amount)
    {
        int availableSpace = GetPinballStockLimit() - pinballNumber;
        return availableSpace >= amount;
    }


    public void ConsumeThrowChanceOnLaunch()
    {
        if (hasStartedThrow) return;

        throwChance--;

        ThrowChanceStarted?.Invoke();

        hasStartedThrow = true;
    }

    public void BallReturned()
    {
        activePinballs--;

        if (pinballNumber == 0 && activePinballs == 0) //Check whether you can proceed to the next round only after discarding all balls
        {
            CheckRound();
        }
    }




    //Init Setting
    private void InitInAwake()
    {
        currentRound = 1;
        rounds = targetScores.Length;
        UpdateTargetScore();
        PreparePinballsForThrow();
        Pinball.leftBounceChance = 0.5f;
        Pinball.activeLeftBounceOffset = 0f;

        throwChance = throwChancesPerRound;
        hasStartedThrow = false;

        InitializeRoundEffectPool();
        UpdateRoundEffectViews(false);


    }

    private void InitInstance()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }



    //Broadcast a notification
    public void NotifyPinballEnteredSlot(ScoreSlot slot)
    {
        PinballEnteredSlot?.Invoke(slot);
    }

    public void NotifyPinballHitPeg(Pinball pinball, Collider2D peg)
    {
        PinballHitPeg?.Invoke(pinball, peg);
    }

    public void NotifyPinballSpawned(Vector3 position)
    {
        PinballSpawned?.Invoke(position);
    }


    /// <Area>
    /// Round Effect Realated
    /// </Area>
    private void InitializeRoundEffectPool()
    {
        List<RoundEffectData.EffectType> effectTypes = new List<RoundEffectData.EffectType>();

        foreach (RoundEffectData effect in roundEffectPool)
        {
            if (effectTypes.Contains(effect.effectType)) continue;

            effectTypes.Add(effect.effectType);
            remainingRoundEffects.Add(effect);
        }
    }

    private void DrawRoundEffect()
    {
        if (remainingRoundEffects.Count == 0) return;

        int index = Random.Range(0, remainingRoundEffects.Count);
        nextRoundEffect = remainingRoundEffects[index];
        remainingRoundEffects.RemoveAt(index);
    }

    private void ApplyRoundEffect()
    {
        if (nextRoundEffect == null) return;

        currentRoundEffect = nextRoundEffect;
        nextRoundEffect = null;

        //Apply RoundEffect
        switch (currentRoundEffect.effectType)
        {
            case RoundEffectData.EffectType.DisableFourthSlotScore:
                ScoreCalculationInScoreSlot += DisableSlotScore;
                SetDisabledSlotText(true);
                break;

            case RoundEffectData.EffectType.DisableRandomPassiveCard:
                disabledPassiveCard = PickRandomCardForRoundDisable();
                if (disabledPassiveCard != null) disabledPassiveCard.DisableForRound();
                break;

            case RoundEffectData.EffectType.FirstBallNoScore:
                ResetFirstBallScoreBlock();
                ScoreCalculationInScoreSlot += BlockFirstBallScore;
                ThrowChanceEnded += ResetFirstBallScoreBlock;
                break;

            case RoundEffectData.EffectType.SingleThrow:
                RoundStarted += SetSingleThrowChance;
                break;

            case RoundEffectData.EffectType.ThrowCostsGold:
                ThrowChanceStarted += DeductGoldOnThrowStart;
                break;

            case RoundEffectData.EffectType.FixedPinballValue15:
                PinballValueCalculating += SetPinballValueTo15;
                break;
        }

       
    }

    public void UpdateRoundEffectViews(bool shopOpen)
    {
        roundEffectView.SetData(shopOpen ? null : currentRoundEffect);
        shopRoundEffectView.SetData(shopOpen ? nextRoundEffect : null);
    }

    private void ClearRoundEffect()
    {

        switch (currentRoundEffect?.effectType)
        {
            case RoundEffectData.EffectType.DisableFourthSlotScore:
                SetDisabledSlotText(false);
                break;

            case RoundEffectData.EffectType.DisableRandomPassiveCard:
                if (disabledPassiveCard != null) disabledPassiveCard.RestoreAfterRound();
                disabledPassiveCard = null;
                break;

            case RoundEffectData.EffectType.FirstBallNoScore:
                ScoreCalculationInScoreSlot -= BlockFirstBallScore;
                ThrowChanceEnded -= ResetFirstBallScoreBlock;
                break;

            case RoundEffectData.EffectType.SingleThrow:
                RoundStarted -= SetSingleThrowChance;
                break;

            case RoundEffectData.EffectType.ThrowCostsGold:
                ThrowChanceStarted -= DeductGoldOnThrowStart;
                break;

            case RoundEffectData.EffectType.FixedPinballValue15:
                PinballValueCalculating -= SetPinballValueTo15;
                break;
        }

        currentRoundEffect = null;
        ScoreCalculationInScoreSlot -= DisableSlotScore;
    }

    //Disable Slot Score Effect Related
    private void DisableSlotScore(ScoreSlot slot, ref float multiplier)
    {
        if (IsSlotScoreDisabled(slot)) multiplier = 0f;
    }

    private void SetDisabledSlotText(bool disabled)
    {
        foreach (ScoreSlot slot in FindObjectsByType<ScoreSlot>(FindObjectsInactive.Include))
        {
            if (!IsSlotScoreDisabled(slot)) continue;

            TMP_Text label = slot.GetComponentInChildren<TMP_Text>(true);
            label.text = disabled ? "X" : string.Format("{0}x", slot.multiplier);
        }
    }

    public bool IsSlotScoreDisabled(ScoreSlot slot)
    {
        switch (currentRoundEffect?.effectType)
        {
            case RoundEffectData.EffectType.DisableFourthSlotScore:
                return slot.position == ScoreSlot.SlotPosition.Fourth;

            default:
                return false;
        }
    }

    //DisableRandomPassiveCard Round Effect Related
    private PassiveCard PickRandomCardForRoundDisable()
    {
        List<PassiveCard> candidates = new List<PassiveCard>();

        foreach (PassiveCard card in PassiveCardInventory.instance.GetComponentsInChildren<PassiveCard>(true))
        {
            if (card.data.effectType == PassiveCardData.EffectType.DuplicateShopSeventhSlot) continue;

            candidates.Add(card);
        }

        if (candidates.Count == 0) return null;

        return candidates[Random.Range(0, candidates.Count)];
    }

    //DisableActiveCards Round Effect Related
    public bool IsActiveCardUseDisabled()
    {
        return currentRoundEffect?.effectType == RoundEffectData.EffectType.DisableActiveCards;
    }

    //SingleThrow Round Effect Related
    private void SetSingleThrowChance()
    {
        throwChance = 1;
    }

    public bool IsSingleThrowRound()
    {
        return currentRoundEffect?.effectType == RoundEffectData.EffectType.SingleThrow;
    }

    //FirstBallNoScore round effect related
    private void BlockFirstBallScore(ScoreSlot slot, ref float multiplier)
    {
        if (firstBallScoreBlockedThisThrow) return;

        firstBallScoreBlockedThisThrow = true;
        multiplier = 0f;
    }

    
    private void ResetFirstBallScoreBlock()
    {
        firstBallScoreBlockedThisThrow = false;
    }

    //ThrowCostsGold round effect related
    private void DeductGoldOnThrowStart()
    {
        ChangeShopGold(-Mathf.Clamp(gold, 0, 2));
    }

    //SixBallLimit round effect related
    private int GetPinballStockLimit()
    {
        if (currentRoundEffect?.effectType == RoundEffectData.EffectType.SixBallLimit)
        {
            return 6 - launchedPinballsThisThrow;
        }

        return int.MaxValue;
    }

    //BlockCardBallsAfterLaunch round effect related
    public bool IsCardBallGenerationLimitedThisRound()
    {
        return currentRoundEffect?.effectType == RoundEffectData.EffectType.BlockCardBallsAfterLaunch;
    }

    public bool CanGenerateCardBall()
    {
        return !hasStartedThrow || !IsCardBallGenerationLimitedThisRound();
    }

    //FixedPinballValue15 round effect related
    private void SetPinballValueTo15(ref float value)
    {
        value = 15f;
    }

    public bool IsPinballValueFixedThisRound()
    {
        return currentRoundEffect?.effectType == RoundEffectData.EffectType.FixedPinballValue15;
    }


    /// <Area>
    /// Round Effect Realated
    /// </Area>

    //Test
    [ContextMenu("Test Pass Round")]
    private void TestPassRound()
    {
        if (!Application.isPlaying || allRoundsFinished) return;

        InGameUIManager ui = InGameUIManager.instance;
        if (ui.shop.activeSelf || ui.skillCardTest.activeSelf) return;

        RecycleRoundPinballs();
        score = Mathf.Max(score, currentTargetScore);
        CheckRound();
    }

}
