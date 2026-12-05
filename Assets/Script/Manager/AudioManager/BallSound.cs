using UnityEngine;

public class BallSound : MonoBehaviour
{
    public AudioClip pegHitClip; // 撞击钉子的音效
    private int comboCount = 0;  // 当前连击数

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 只有撞到 Tag 为 "Peg" 的物体才触发连击升调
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

    // 弹珠重新激活（或新一轮发射）时自动重置连击音高
    private void OnEnable()
    {
        comboCount = 0;
    }

    // 如果你的弹珠每回合不销毁也不隐藏，在出界脚本里调用此方法重置
    public void ResetCombo()
    {
        comboCount = 0;
    }
}