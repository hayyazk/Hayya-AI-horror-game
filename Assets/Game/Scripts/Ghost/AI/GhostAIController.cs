using System.Collections;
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
    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public PlayerCharacter Target => _target;
    public SightPerception SightPerception => _sightPerception;
    public bool IsJumpscaring { get; private set; }

    public UnityEvent OnDespawn;

    void Start()
    {
        BehaviorGraphAgent.SetVariableValue("LastSeenPosition", _spawnPosition.position);
        SightPerception.LastSeenPosition = _spawnPosition.position;
    }

    public void Despawn()
    {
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

            GameEventManager.Instance.TriggerEvent("KillerJumpscareEvent");
        }
    }
}
