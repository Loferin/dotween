public class ExtraPanelController : IUIState
{
    private ExtraPanelView _view;
    private UISwitcher _switcher;
    private Score _score;
    private ISaver _saver;

    public ExtraPanelController(ExtraPanelView view, UISwitcher switcher, Score score, ISaver saver)
    {
        _view = view;
        _switcher = switcher;
        _score = score;
        _saver = saver;
    }

    public void Enter()
    {
        _view.AddCloseListener(Close);
        _view.AddCollectListener(Collect);
        _view.SetScore(_score.Value);
    }

    public void Exit()
    {
        _view.RemoveCloseListener(Close);
        _view.RemoveCollectListener(Collect);

        _saver.SaveScore("score.json");
    }

    private void Close()
    {
        _switcher.ShowMain();
    }

    private void Collect()
    {
        _score.Add();
        _view.SetScore(_score.Value);
    }
}
