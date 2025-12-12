using UnityEngine;
using UnityEngine.UI;

public class ExtraPanelView : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _collectButton;
    [SerializeField] private Text _scoreText;

    public void AddCloseListener(UnityEngine.Events.UnityAction action)
    {
        _closeButton.onClick.AddListener(action);
    }

    public void RemoveCloseListener(UnityEngine.Events.UnityAction action)
    {
        _closeButton.onClick.RemoveListener(action);
    }

    public void AddCollectListener(UnityEngine.Events.UnityAction action)
    {
        _collectButton.onClick.AddListener(action);
    }

    public void RemoveCollectListener(UnityEngine.Events.UnityAction action)
    {
        _collectButton.onClick.RemoveListener(action);
    }

    public void SetScore(int value)
    {
        _scoreText.text = value.ToString();
    }
}
