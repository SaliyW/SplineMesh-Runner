using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    [SerializeField] private SplineFollower _splineFollower;
    [SerializeField] private PlayerAnimator _animator;

    public event UnityAction Finished;
    public event UnityAction Lost;

    public void StartLevel()
    {
        _splineFollower.Enable();
        _animator.SetRun();
    }

    public void Finish()
    {
        _splineFollower.Disable();
        _animator.SetFinish();
        Finished?.Invoke();
    }

    public void Lose()
    {
        _splineFollower.Disable();
        _animator.SetLoose();
        Lost?.Invoke();
    }
}