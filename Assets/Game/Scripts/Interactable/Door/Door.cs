using UnityEngine;
using UnityEngine.Events;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private string _name;
    [SerializeField] protected Transform _doorTransform;
    [SerializeField] protected float _duration = 1f;
    [SerializeField] protected bool _isLocked;
    [SerializeField] protected string _keyID;
    protected bool _isAnimating;
    protected bool _isOpen;
    protected Coroutine _animatingDoorCoroutine;
    
    public string Name => _name;
    public bool IsAnimating => _isAnimating;

    public UnityEvent OnDoorOpen;
    public UnityEvent OnDoorClose;
    public UnityEvent OnLockedDoorOpen;

    [ContextMenu("Interact Door")]
    public void Interact(PlayerCharacter character)
    {
        if (_isLocked)
        {
            bool hasKey = character.Inventory.CheckItem(_keyID);
            if (hasKey)
            {
                _isLocked = false;
                Open();
            } 
            else
            {
                OnLockedDoorOpen?.Invoke();
            }
        }
        else
        {
            if (_isOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }
    public virtual void Open()
    {
        _isOpen = true;
        OnDoorOpen?.Invoke();
    }

    public virtual void Close()
    {
        _isOpen = false;
        OnDoorClose?.Invoke();
    }

    public void ToggleLock(bool value)
    {
        _isLocked = value;
    }
}