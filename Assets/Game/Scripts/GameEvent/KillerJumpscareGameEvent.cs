using System.Collections;
using UnityEditor.Animations;
using UnityEngine;

public class KillerJumpscareGameEvent : GameEventBase
{
    [SerializeField] private Animator _killerAnimator;
    [SerializeField] private Transform _jumpscarePosition;
    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private float _deathDelay = 0.8f;

    [SerializeField] private GhostAIController _aiController;
    [SerializeField] private Transform _killerObject;

    private Coroutine _jumpscareCoroutine;

    public override void Trigger()
    {
        if (_jumpscareCoroutine != null)
        {
            StopCoroutine(_jumpscareCoroutine);
        }

        _jumpscareCoroutine = StartCoroutine(JumpscareSequence());

        base.Trigger();
    }

    private IEnumerator JumpscareSequence()
    {
        _player.Camera.SetCameraInputEnabled(false);
        _player.Movement.SetEnabled(false);
        _player.InteractDetector.SetEnabled(false);
        _player.Camera.ResetCameraRotation();
        _aiController.NavMeshAgent.enabled = false;
        _aiController.BehaviorGraphAgent.enabled = false;

        if (_player != null)
        {
            _killerObject.position = _jumpscarePosition.position;
            
            Vector3 targetPosition = new Vector3(_player.Camera.transform.position.x, _killerObject.position.y, _player.Camera.transform.position.z);
            _killerObject.LookAt(targetPosition);
        }

        if (_killerAnimator != null)
        {
            _killerAnimator.SetTrigger("Attack");
        }

        if (_deathDelay > 0f)
        {
            yield return new WaitForSeconds(_deathDelay);
        }

        if (_player != null)
        {
            _player.Death();
        }

        Finish();
    }
}
