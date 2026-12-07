using UnityEngine;

public class BallSound : MonoBehaviour
{
    public AudioClip pegHitClip; // Added by Yixiao Tian: Peg hit sound effect.
    private int comboCount = 0;  // Added by Yixiao Tian: Current combo count.

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Added by Yixiao Tian: Only hits on objects tagged "Peg" advance the combo pitch.
        {
            if (other.CompareTag("Peg"))
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlayComboSFX(pegHitClip, comboCount);
                }
                comboCount++;
            }
        }
    }

    // Added by Yixiao Tian: Reset combo pitch progression when the pinball is reactivated or launched for a new round.
    private void OnEnable()
    {
        comboCount = 0;
    }

    // Added by Yixiao Tian: Call this from the out-of-bounds script if the pinball stays active between rounds.
    public void ResetCombo()
    {
        comboCount = 0;
    }
}