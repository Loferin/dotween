using UnityEngine;

public class MainUIController : IUIState
{
    private MainView _view;
    private UISwitcher _switcher;

    public MainUIController(MainView view, UISwitcher switcher)
    {
        _view = view;
        _switcher = switcher;
    }

    public void Enter()
    {
        _view.AddOpenListener(OpenExtraPanel);
    }

    public void Exit()
    {
        _view.RemoveOpenListener(OpenExtraPanel);
    }

    private void OpenExtraPanel()
    {
        _switcher.ShowExtra();
    }
}
