using UnityEngine;

public class LevelStart : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private StartButton _button;

    private void Start()
    {
        _button.Clicked += OnClick;
    }

    private void OnClick()
    {
        _button.Clicked -= OnClick;
        _player.StartLevel();
    }
}
