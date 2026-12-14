using System.Collections;
using System.Linq.Expressions;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class GhostAIController : MonoBehaviour
{
    [SerializeField] private BehaviorGraphAgent _behaviorGraphAgent;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private PlayerCharacter _target;
    [SerializeField] private SightPerception _sightPerception;
    [SerializeField] private Transform _spawnPosition;
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _chasingAudio;
    [SerializeField] private AudioSource _jumpscareAudio;
    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public PlayerCharacter Target => _target;
    public SightPerception SightPerception => _sightPerception;
    public bool IsJumpscaring { get; private set; }
    public bool IsDead { get; set; }

    public UnityEvent OnDespawn;

    void Start()
    {
        BehaviorGraphAgent.SetVariableValue("LastSeenPosition", _spawnPosition.position);
        SightPerception.LastSeenPosition = _spawnPosition.position;
    }

    void Update()
    {
        if (SightPerception.CanSeePlayer && Target.IsHiding == false && _chasingAudio.isPlaying == false && IsDead == false)
        {
            _chasingAudio.Play();
        }
    }

    public void Despawn()
    {
        _chasingAudio.Stop();
        StartCoroutine(DespawnAfterEndOfFrame());
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
        if (_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.SetVariableValue("CanSeeTarget", false);
            _behaviorGraphAgent.enabled = false;
        }

        if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh)
        {
            _navMeshAgent.ResetPath();
            _navMeshAgent.enabled = false;
        }

        OnDespawn?.Invoke();

        yield return new WaitForEndOfFrame();
        gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (IsJumpscaring) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            IsJumpscaring = true;

            if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.ResetPath();
            }

            // GameEventManager.Instance.TriggerEvent("KillerJumpscareEvent");
        }
    }

    public void StartJumpscare()
    {
        _jumpscareAudio.Play();
        StartCoroutine(JumpscareSequence());
    }

    private IEnumerator JumpscareSequence()
    {
        _target.Camera.SetCameraInputEnabled(false);
        _target.Movement.SetEnabled(false);
        _target.InteractDetector.SetEnabled(false);
        _target.Camera.ResetCameraRotation();
        _navMeshAgent.enabled = false;
        _behaviorGraphAgent.enabled = false;

        if (_target != null)
        {
            Vector3 jumpscarePosition = _target.Camera.transform.position - _target.transform.forward * 0.5f;
            _navMeshAgent.Warp(jumpscarePosition);

            Vector3 lookPosition = new Vector3(
                _target.Camera.transform.position.x,
                gameObject.transform.position.y, 
                _target.Camera.transform.position.z
            );
            gameObject.transform.LookAt(lookPosition);
        }

        if (_animator != null)
        {
            _animator.SetTrigger("Attack");
        }

        yield return new WaitForSeconds(2f);

        if (_target != null)
        {
            _target.Death();
        }
    }
}
