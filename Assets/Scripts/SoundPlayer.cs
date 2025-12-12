using UnityEngine;

public class SoundPlayer : ISoundPlayer
{
    private AudioSource _source;
    private AudioClip _open;
    private AudioClip _close;

    public SoundPlayer(AudioSource source, AudioClip open, AudioClip close)
    {
        _source = source;
        _open = open;
        _close = close;
    }

    public void PlayOpenSound() => _source.PlayOneShot(_open);
    public void PlayCloseSound() => _source.PlayOneShot(_close);
}
