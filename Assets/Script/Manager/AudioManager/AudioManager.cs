using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [HideInInspector] public static AudioManager instance;

    [Header("音频播放器")]
    public AudioSource comboSource;  // 新增：专门播弹珠连击音效

    [Header("连击音高设置")]
    public float basePitch = 1.0f;   // 新增：初始音高
    public float pitchStep = 0.06f;  // 新增：每次连击升高的幅度
    public float maxPitch = 2.0f;    // 新增：最高音高限制

    public AudioSource commonSource; // 新增：用于播放 UI 和全局音效的常驻播放器

    public void Awake()
    {
        instance = this;
    }

    // 新增：根据连击数动态升调播放
    public void PlayComboSFX(AudioClip clip, int comboCount)
    {
        if (comboSource == null || clip == null) return;

        float targetPitch = Mathf.Min(basePitch + comboCount * pitchStep, maxPitch);
        comboSource.pitch = targetPitch;
        comboSource.PlayOneShot(clip);
    }

    // 新增：专门给 UIButtonSound 等脚本调用的方法
    public void PlayGlobalSFX(AudioClip clip)
    {
        if (commonSource == null || clip == null) return;
        commonSource.PlayOneShot(clip);
    }

    // 原有的三个方法保持不变
    public void PlaySFX(AudioSource source, AudioClip clip)
    {
        source.PlayOneShot(clip);
    }

    public void PlayLoopSound(AudioSource source)
    {
        source.Play();
    }

    public void StopLoopSound(AudioSource source)
    {
        source.Stop();
    }

}
