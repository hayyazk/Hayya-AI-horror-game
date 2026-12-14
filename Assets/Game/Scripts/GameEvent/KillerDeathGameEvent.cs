using System.Collections;
using UnityEngine;

public class KillerDeathGameEvent : GameEventBase
{
    [SerializeField] private Animator _vengefulAnimator;
    [SerializeField] private Animator _killerAnimator;
    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private float _deathDelay = 0.5f;
    [SerializeField] private Transform _playerPosition;
    [SerializeField] private Transform _killerPosition;
    [SerializeField] private GameObject _vengefulObject;
    [SerializeField] private GhostAIController _killerController;
    [SerializeField] private GameObject _key;

    private Coroutine _deathCoroutine;

    public override void Trigger()
    {
        _killerController.IsDead = true;
        
        if (_deathCoroutine != null)
        {
            StopCoroutine(_deathCoroutine);
        }

        _deathCoroutine = StartCoroutine(DeathSequence());

        base.Trigger();
    }

    private IEnumerator DeathSequence()
    {
        if (_vengefulObject != null)
        {
            _vengefulObject.SetActive(true);
        }

        if (_player != null)
        {
            _player.Camera.SetCameraInputEnabled(false);
            _player.Movement.SetEnabled(false);
            _player.InteractDetector.SetEnabled(false);
            
            _player.gameObject.transform.position = _playerPosition.position;
            _player.Camera.SetPanAxisValue(_playerPosition.eulerAngles.y);        
        }

        if (_killerController != null && _killerPosition != null)
        {
            _killerController.BehaviorGraphAgent.enabled = false;
            _killerController.NavMeshAgent.enabled = false;

            _killerController.gameObject.transform.position = _killerPosition.position;
        }

        if (_killerAnimator != null)
        {
            _killerAnimator.SetTrigger("Attack");
        }

        if (_vengefulAnimator != null)
        {
            _vengefulAnimator.SetTrigger("Attack");
        }

        if (_deathDelay > 0f)
        {
            yield return new WaitForSeconds(_deathDelay);
        }

        if (_killerAnimator != null)
        {
            _killerAnimator.SetTrigger("Death");
        }

        if (_deathDelay > 0f)
        {
            yield return new WaitForSeconds(_deathDelay);
        }

        Finish();
    }

    public override void Finish()
    {
        if (_vengefulObject != null)
        {
            _vengefulObject.SetActive(false);
        }

        if (_player != null)
        {
            _player.Camera.SetCameraInputEnabled(true);
            _player.Movement.SetEnabled(true);
            _player.InteractDetector.SetEnabled(true);
        }

        if (_key != null)
        {
            _key.SetActive(true);
        }
        
        base.Finish();
    }
}
