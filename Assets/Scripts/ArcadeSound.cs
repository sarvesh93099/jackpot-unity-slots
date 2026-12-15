using UnityEngine;

public sealed class ArcadeSound
{
    public enum Cue { Select, Pull, Stop, Win, Sevens }

    private readonly AudioSource source;
    private readonly AudioClip[] effects = new AudioClip[5];

    private readonly AudioSource music;
    public bool MusicOn => music.isPlaying;

    public void ToggleMusic()
    {
        if (MusicOn) music.Stop();
        else music.Play();
    }

    public bool Enabled => !source.mute;

    public ArcadeSound(GameObject owner)
    {
        if (Object.FindAnyObjectByType<AudioListener>() == null)
            owner.AddComponent<AudioListener>();

        source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        music = owner.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = .36f;
        music.clip = Resources.Load<AudioClip>("Arcade/NeonSwing");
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
