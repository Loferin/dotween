using UnityEngine;
using UnityEngine.UI;

public class MainView : MonoBehaviour
{
    [SerializeField] private Button _openButton;

    public void AddOpenListener(UnityEngine.Events.UnityAction action)
    {
        _openButton.onClick.AddListener(action);
    }

    public void RemoveOpenListener(UnityEngine.Events.UnityAction action)
    {
        _openButton.onClick.RemoveListener(action);
    }
}
