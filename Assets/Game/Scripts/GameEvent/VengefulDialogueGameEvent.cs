using System.Collections;
using UnityEngine;

public class VengefulDialogueGameEvent : GameEventBase
{
    [SerializeField] private GameObject _ghostObject;
    [SerializeField] private Animator _ghostAnimator;
    [SerializeField] private string _animationTrigger;
    [SerializeField] private bool _isDestroyAfterFinished;
    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private Transform _playerPosition;
    [SerializeField] private GhostAIController _aiController;

    private Coroutine _dialogueCoroutine;

    public override void Trigger()
    {
        if (_dialogueCoroutine != null)
        {
            StopCoroutine(_dialogueCoroutine);
        }

        _dialogueCoroutine = StartCoroutine(DialogueCoroutine());

        base.Trigger();
    }

    private IEnumerator DialogueCoroutine()
    {
        if (_ghostObject != null)
        {
            _ghostObject.SetActive(true);
            if (_ghostAnimator != null && _animationTrigger != null)
            {
                _ghostAnimator.SetTrigger(_animationTrigger);
            }
        }

        _player.Camera.SetCameraInputEnabled(false);
        _player.Movement.SetEnabled(false);
        _player.InteractDetector.SetEnabled(false);

        _player.gameObject.transform.position = _playerPosition.position;
        _player.Camera.ResetCameraRotation();
        _player.Camera.SetPanAxisValue(_playerPosition.eulerAngles.y);
        
        DialogueManager.Instance.StartDialogue(4);
        yield return new WaitForSeconds(35f);

        Finish();
    }

    public override void Finish()
    {
        if (_ghostObject != null && _isDestroyAfterFinished)
        {
            Destroy(_ghostObject);
        }

        // _aiController.Despawn();

        _player.Camera.SetCameraInputEnabled(true);
        _player.Movement.SetEnabled(true);
        _player.InteractDetector.SetEnabled(true);

        base.Finish();
    }
}
