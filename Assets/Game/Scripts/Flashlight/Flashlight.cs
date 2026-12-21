using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [SerializeField] Light _light;
    [SerializeField] PlayerCharacter _owner;
    [SerializeField] private float _initialBatteryLevel = 100;
    [SerializeField] private float _batteryDrainRate = 1;
    private float _batteryLevel;
    public bool HasFlashlight => _owner.Inventory.CheckItem("Flashlight_001");
    public bool HasBattery => _batteryLevel > 0;
    public float BatteryLevel => _batteryLevel;

    private void Awake()
    {
        _batteryLevel = _initialBatteryLevel;
        HUDManager.Instance.BatteryLevelUI.SetBatteryFill(_batteryLevel, _initialBatteryLevel);
    }
    public void UseFlashlight()
    {
        if (HasFlashlight && _light != null)
        {
            if (HasBattery)
            {
                _light.enabled = !_light.enabled;
            }
            else
            {
                _light.enabled = false;
            }
        }
    }

    private void UpdateFlashlightRotation()
    {
        _light.transform.rotation = Camera.main.transform.rotation;
    }

    private void UpdateBatteryLevel()
    {
        if (_light != null && _light.enabled)
        {
            if (HasBattery)
            {
                _batteryLevel -= _batteryDrainRate * Time.deltaTime;
            }
            else
            {
                _batteryLevel = 0;
                _light.enabled = false;
            }

            HUDManager.Instance.BatteryLevelUI.SetBatteryFill(_batteryLevel, _initialBatteryLevel);
        }
    }

    public void RefillBatteryLevel()
    {
        _batteryLevel = _initialBatteryLevel;
        HUDManager.Instance.BatteryLevelUI.SetBatteryFill(_batteryLevel, _initialBatteryLevel);
    }

    private void Update()
    {
        UpdateFlashlightRotation();
        UpdateBatteryLevel();
    }

    public void ApplyBatteryLevel(float batteryLevel)
    {
        _batteryLevel = batteryLevel;
        HUDManager.Instance.BatteryLevelUI.SetBatteryFill(_batteryLevel, _initialBatteryLevel);
    }
}
