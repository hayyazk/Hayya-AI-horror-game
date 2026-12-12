using UnityEngine;

public class VengefulController : MonoBehaviour
{
    [SerializeField] private bool _jumpscareEnabled;
    [SerializeField] private string _eventID;
    public bool IsJumpscaring;
    
    private void OnCollisionEnter(Collision collision)
    {
        if (IsJumpscaring) return;

        if (_jumpscareEnabled && collision.gameObject.CompareTag("Player"))
        {
            IsJumpscaring = true;
            GameEventManager.Instance.TriggerEvent(_eventID);
        }
    }
}
