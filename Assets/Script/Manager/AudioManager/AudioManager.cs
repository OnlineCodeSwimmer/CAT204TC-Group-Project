using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [HideInInspector] public static AudioManager instance;

    [Header("Audio Players")]
    public AudioSource comboSource;  // Added by Yixiao Tian: Pinball combo sound effect player.
    public AudioSource commonSource; // Added by Yixiao Tian: Persistent player for UI and global sound effects.

    [Header("Combo Pitch Settings")]
    public float basePitch = 1.0f;   // Added by Yixiao Tian: Starting pitch.
    public float pitchStep = 0.06f;  // Added by Yixiao Tian: Pitch increase for each consecutive hit.
    public float maxPitch = 2.0f;    // Added by Yixiao Tian: Maximum pitch.
    public float pitchJitter = 0.03f; // Added by Yixiao Tian: Slight random pitch variation per hit.

    [Header("Effect Loop Audio")]
    public AudioClip goldenEdgeLoopClip; // Added by Yixiao Tian: Looping SFX for golden edge flow.
    [Range(0f, 1f)] public float goldenEdgeVolume = 0.5f;


    public void Awake()
    {
        InitInstance();
    }

    // Added by Yixiao Tian: Increase the playback pitch based on the combo count.
    public void PlayComboSFX(AudioClip clip, int comboCount, float volumeScale = 1.0f)
    {
        if (comboSource == null || clip == null) return;

        float randomOffset = Random.Range(-pitchJitter, pitchJitter);
        float targetPitch = Mathf.Min(basePitch + comboCount * pitchStep + randomOffset, maxPitch);

        comboSource.pitch = targetPitch;
        comboSource.PlayOneShot(clip, volumeScale);
    }

    // Added by Yixiao Tian: Play shared sound effects requested by scripts such as UIButtonSound.
    public void PlayGlobalSFX(AudioClip clip)
    {
        if (commonSource == null || clip == null) return;
        commonSource.PlayOneShot(clip);
    }

    // Added by Yixiao Tian: Existing methods for sound effects and looping audio.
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

    //Init Related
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
}