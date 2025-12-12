using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private UISwitcher switcher;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    private void Start()
    {
        var locator = new ServiceLocator();

        locator.Register<IFadeService>(new FadeService());
        locator.Register<ISoundPlayer>(new SoundPlayer(audioSource, openSound, closeSound));

        switcher.Init(locator);
    }
}
