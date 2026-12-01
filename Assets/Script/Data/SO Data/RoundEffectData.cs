using UnityEngine;



[CreateAssetMenu(fileName = "RoundEffectData", menuName = "Round Data/Round Effect")]
public class RoundEffectData : ScriptableObject
{
    public enum EffectType
    {
        DisableFourthSlotScore,
        DisableRandomPassiveCard,
        DisableActiveCards,
        SingleThrow,
        FirstBallNoScore,
        ThrowCostsGold,
        SixBallLimit,
        BlockCardBallsAfterLaunch,
        FixedPinballValue15


    }

    [TextArea] public string description;
    public Sprite logo;
    public EffectType effectType = EffectType.DisableFourthSlotScore;
}
