using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private readonly int Run = Animator.StringToHash(nameof(Run));
    private readonly int Finish = Animator.StringToHash(nameof(Finish));
    private readonly int Lose = Animator.StringToHash(nameof(Lose));

    [SerializeField] private Animator _animator;

    public void SetRun()
    {
        _animator.SetTrigger(Run);
    }

    public void SetFinish()
    {
        _animator.SetTrigger(Finish);
    }

    public void SetLoose()
    {
        _animator.SetTrigger(Lose);
    }
}
