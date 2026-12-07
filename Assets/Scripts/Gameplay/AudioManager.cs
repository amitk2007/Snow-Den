using UnityEngine;

/// <summary>Plays music and sounds with the volumes from the settings. Lives on the boot root.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Current { get; private set; }

    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioSource loop;

    public AudioLibrary Library { get; private set; }
    AudioClip loopClip;
    float loopUntil;

    public void Init(AudioLibrary library)
    {
        Current = this;
        Library = library;
        ApplyVolumes();
    }

    public void ApplyVolumes()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(PrefsKeys.MasterVolume, 0.8f);
        music.volume = PlayerPrefs.GetFloat(PrefsKeys.MusicVolume, 0.5f);
        float s = PlayerPrefs.GetFloat(PrefsKeys.SfxVolume, 0.8f);
        sfx.volume = s;
        loop.volume = s * 0.6f;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || music.clip == clip) return;
        music.clip = clip;
        music.loop = true;
        music.Play();
    }

    public void Play(AudioClip clip, float volume = 1f, float pitchJitter = 0f)
    {
        if (clip == null) return;
        sfx.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
        sfx.PlayOneShot(clip, volume);
    }

    public void PlayAny(AudioClip[] clips, float volume = 1f)
    {
        if (clips == null || clips.Length == 0) return;
        Play(clips[Random.Range(0, clips.Length)], volume, 0.08f);
    }

    /// <summary>Keeps a loop (blower, flame, cracking) playing while called every frame or so.</summary>
    public void HoldLoop(AudioClip clip, float seconds = 0.2f)
    {
        if (clip == null) return;
        loopUntil = Time.unscaledTime + seconds;
        if (loopClip == clip && loop.isPlaying) return;
        loopClip = clip;
        loop.clip = clip;
        loop.loop = true;
        loop.Play();
    }

    void Update()
    {
        if (loop.isPlaying && Time.unscaledTime > loopUntil)
        {
            loop.Stop();
            loopClip = null;
        }
    }
}
