using UnityEngine;

public class HUDManager : MonoBehaviour
{
    [SerializeField] private StaminaUI _staminaUI;
    [SerializeField] private BatteryLevelUI _batteryLevelUI;
    [SerializeField] private InteractionInfoUI _interactionInfoUI;
    [SerializeField] private CrosshairUI _crosshairUI;
    [SerializeField] private DialogueUI _dialogueUI;

    private static HUDManager _instance;

    public static HUDManager Instance => _instance;

    public StaminaUI StaminaUI => _staminaUI;
    public BatteryLevelUI BatteryLevelUI => _batteryLevelUI;
    public InteractionInfoUI InteractionInfoUI => _interactionInfoUI;
    public CrosshairUI CrosshairUI => _crosshairUI;
    public DialogueUI DialogueUI => _dialogueUI;

    void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public void HideHUD()
    {
        _staminaUI.SetVisible(false);
        _batteryLevelUI.SetVisible(false);
        _interactionInfoUI.SetVisible(false);
        _dialogueUI.SetVisisble(false);
    }
}
