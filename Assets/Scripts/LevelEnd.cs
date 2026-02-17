using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private WinView _winView;
    [SerializeField] private LoseView _loseView;

    private void Start()
    {
        _player.Finished += OnFinished;
        _player.Lost += OnLost;

    }
    private void OnFinished()
    {
        End();
        _winView.Enable();
    }

    private void OnLost()
    {
        End();
        _loseView.Enable();
    }

    private void End()
    {
        _player.Finished -= OnFinished;
        _player.Lost -= OnLost;
    }
}