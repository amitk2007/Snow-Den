using UnityEngine;

/// <summary>Every sound the game plays, in one asset held by the boot root.</summary>
[CreateAssetMenu(menuName = "Snow-Den/Audio Library", fileName = "AudioLibrary")]
public class AudioLibrary : ScriptableObject
{
    [Header("Snow")]
    public AudioClip[] crunch;
    public AudioClip blowerLoop;
    public AudioClip flameLoop;
    public AudioClip meltHiss;
    public AudioClip iceChip;
    public AudioClip iceBreak;
    public AudioClip coin;

    [Header("Devices")]
    public AudioClip digUp;
    public AudioClip pickup;
    public AudioClip drop;
    public AudioClip crackLoop;
    public AudioClip payout;
    public AudioClip buy;
    public AudioClip gateOpen;
    public AudioClip fileUnlocked;
    public AudioClip detectorBeep;

    [Header("Pranks")]
    public AudioClip snowballThrow;
    public AudioClip snowballHit;
    public AudioClip buryThump;
    public AudioClip slide;
    public AudioClip ringtone;
    public AudioClip popup;

    [Header("UI")]
    public AudioClip click;
    public AudioClip error;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip endingMusic;
}
