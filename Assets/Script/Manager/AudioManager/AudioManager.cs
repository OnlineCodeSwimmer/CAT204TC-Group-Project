using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [HideInInspector] public static AudioManager instance;
    public AudioSource commonSource; // 新增：用于播放 UI 和全局音效的常驻播放器

    public void Awake()
    {
        instance = this;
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
