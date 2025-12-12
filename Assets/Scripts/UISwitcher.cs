using UnityEngine;
using UnityEngine.UI;

public class UISwitcher : MonoBehaviour
{
    public MainView mainView;
    public ExtraPanelView extraView;

    private IUIState _current;
    private IUIState _mainState;
    private IUIState _extraState;

    private IFadeService _fade;
    private ISoundPlayer _sound;

    public void Init(IService services)
    {
        _fade = services.GetService<IFadeService>();
        _sound = services.GetService<ISoundPlayer>();

        Score score = new Score();
        ISaver saver = new JsonSaver(score);

        _mainState = new MainUIController(mainView, this);
        _extraState = new ExtraPanelController(extraView, this, score, saver);

        ShowMain();
    }

    public void ShowMain()
    {
        SwitchState(_mainState);

        extraView.gameObject.SetActive(false);
        mainView.gameObject.SetActive(true);
    }

    public void ShowExtra()
    {
        SwitchState(_extraState);

        mainView.gameObject.SetActive(false);
        extraView.gameObject.SetActive(true);

        _sound.PlayOpenSound();
        _fade.FadeIn(extraView.GetComponent<Image>(), 0.3f);
    }

    private void SwitchState(IUIState next)
    {
        _current?.Exit();
        _current = next;
        _current.Enter();
    }
}
