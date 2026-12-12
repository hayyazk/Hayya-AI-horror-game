using UnityEngine;

public class ShowGhostGameEvent : GameEventBase
{
    [SerializeField] private GameObject _ghostObject;
    [SerializeField] private Animator _ghostAnimator;
    [SerializeField] private string _animationTrigger;
    [SerializeField] private bool _isDestroyAfterFinished;

    public override void Trigger()
    {
        if (_ghostObject != null)
        {
            _ghostObject.SetActive(true);
            if (_ghostAnimator != null && _animationTrigger != null)
            {
                _ghostAnimator.SetTrigger(_animationTrigger);
            }
        }
        base.Trigger();
    }

    public override void Finish()
    {
        if (_ghostObject != null && _isDestroyAfterFinished)
        {
            Destroy(_ghostObject);
        }
        base.Finish();
    }
}
