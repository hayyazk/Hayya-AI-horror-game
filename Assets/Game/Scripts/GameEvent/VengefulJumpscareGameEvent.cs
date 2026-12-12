using System.Collections;
using UnityEditor.Animations;
using UnityEngine;

public class VengfulJumpscareGameEvent : GameEventBase
{
    [SerializeField] private Animator _vengefulAnimator;
    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private float _deathDelay = 2.0f;
    [SerializeField] private Transform _playerPosition;
    [SerializeField] private Transform _vengefulObject;
    [SerializeField] private VengefulController _controller;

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
        if (_player != null)
        {
            _player.Camera.SetCameraInputEnabled(false);
            _player.Movement.SetEnabled(false);
            _player.InteractDetector.SetEnabled(false);
            
            _player.gameObject.transform.position = _playerPosition.position;           
            
            Vector3 targetPosition = new Vector3(_player.Camera.transform.position.x, _vengefulObject.position.y, _player.Camera.transform.position.z);
            _vengefulObject.LookAt(targetPosition);
        }

        if (_vengefulAnimator != null)
        {
            _vengefulAnimator.SetTrigger("Attack");
        }

        if (_deathDelay > 0f)
        {
            yield return new WaitForSeconds(_deathDelay);
        }

        Finish();
    }

    public override void Finish()
    {
        _player.gameObject.transform.position = _playerPosition.position + new Vector3(4, 0, 0);
        _player.Camera.SetCameraInputEnabled(true);
        _player.Movement.SetEnabled(true);
        _player.InteractDetector.SetEnabled(true);
        _controller.IsJumpscaring = false;
        base.Finish();
    }
}
