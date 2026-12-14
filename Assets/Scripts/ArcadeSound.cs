using UnityEngine;

public sealed class ArcadeSound
{
    public enum Cue { Select, Pull, Stop, Win, Sevens }

    private readonly AudioSource source;
    private readonly AudioClip[] effects = new AudioClip[5];

    public bool Enabled => !source.mute;

    public ArcadeSound(GameObject owner)
    {
        if (Object.FindAnyObjectByType<AudioListener>() == null)
            owner.AddComponent<AudioListener>();

        source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = .55f;
        for (int i = 0; i < effects.Length; i++)
            effects[i] = Resources.Load<AudioClip>("Arcade/" + (Cue)i);
    }

    public void Toggle()
    {
        source.mute = !source.mute;
        Play(Cue.Select);
    }

    public void Play(Cue cue)
    {
        if (Enabled) source.PlayOneShot(effects[(int)cue]);
    }
}
