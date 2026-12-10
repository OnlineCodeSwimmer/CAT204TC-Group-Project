using UnityEngine;

public class BallSound : MonoBehaviour
{
    [Header("≤Ó∑÷“Ù…´≥ÿ (Random Container)")]
    public AudioClip[] pegHitClips; // Added by Yixiao Tian: Peg hit sound effects.

    [Header("ÀÊª˙“Ù¡ø∑∂Œß (Volume Randomizer)")]
    [Range(0.5f, 1f)] public float minVolume = 0.85f;
    [Range(0.5f, 1f)] public float maxVolume = 1.0f;

    private int comboCount = 0;  // Added by Yixiao Tian: Current combo count.
    private int lastClipIndex = -1; // Record the index of the last playback to prevent consecutive repeats.

    // Added by Yixiao Tian: Only hits on objects tagged "Peg" advance the combo pitch.
    private void OnTriggerEnter2D(Collider2D other)
    {
        TryPlayPegHit(other.gameObject);
    }

    // Added by Yixiao Tian: Also support physical bounce collisions when Is Trigger is unchecked.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryPlayPegHit(collision.gameObject);
    }

    private void TryPlayPegHit(GameObject hitObject)
    {
        if (hitObject.CompareTag("Peg"))
        {
            AudioClip clip = GetRandomClip();
            if (clip != null && AudioManager.instance != null)
            {
                float randomVol = Random.Range(minVolume, maxVolume);
                AudioManager.instance.PlayComboSFX(clip, comboCount, randomVol);
            }
            comboCount++;
        }
    }

    // Replica Wwise  Avoid Repeating Last
    private AudioClip GetRandomClip()
    {
        if (pegHitClips == null || pegHitClips.Length == 0) return null;
        if (pegHitClips.Length == 1) return pegHitClips[0];

        int index;
        do
        {
            index = Random.Range(0, pegHitClips.Length);
        } while (index == lastClipIndex);

        lastClipIndex = index;
        return pegHitClips[index];
    }

    // Added by Yixiao Tian: Reset combo pitch progression when the pinball is reactivated or launched for a new round.
    private void OnEnable()
    {
        comboCount = 0;
        lastClipIndex = -1;
    }

    // Added by Yixiao Tian: Call this from the out-of-bounds script if the pinball stays active between rounds.
    public void ResetCombo()
    {
        comboCount = 0;
    }
}