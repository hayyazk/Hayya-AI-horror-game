using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private PlayerCharacterMovement _movement;
    [SerializeField] private PlayerCharacterStamina _stamina;
    [SerializeField] private InventoryManager _inventory;
    [SerializeField] private InteractDetector _interactDetector;
    [SerializeField] private CameraManager _camera;
    [SerializeField] private InputManager _input;
    [SerializeField] private Flashlight _flashlight;

    public PlayerCharacterMovement Movement => _movement;
    public PlayerCharacterStamina Stamina => _stamina;
    public InventoryManager Inventory => _inventory;
    public InteractDetector InteractDetector => _interactDetector;
    public CameraManager Camera => _camera;
    public InputManager Input => _input;
    public Flashlight Flashlight => _flashlight;

    public bool IsHiding {get; private set;}

    public UnityEvent OnDeath;

    public void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        StartCoroutine(StartingDialogue());
    }

    private IEnumerator StartingDialogue()
    {
        yield return new WaitForSeconds(1f);

        DialogueManager.Instance.StartDialogue(1);
    }

    public void Death()
    {
        OnDeath?.Invoke();
        print("BOO!");
    }

    public void SetIsHiding(bool isHiding)
    {
        IsHiding = isHiding;
    }
}
