using UnityEngine;
using UnityEngine.UI;

public class BatteryLevelUI : MonoBehaviour
{
    [SerializeField] private GameObject _uiObject;
    [SerializeField] private Image _batteryFill;
    [SerializeField] private Color _highColor = Color.green;
    [SerializeField] private Color _mediumColor = Color.yellow;
    [SerializeField] private Color _lowColor = Color.red;

    
    public void SetVisible(bool value)
    {
        _uiObject?.SetActive(value);
    }

    public void SetBatteryFill(float value, float maxValue = 100)
    {
        if (_batteryFill != null)
        {
            float amount = value / maxValue;
            _batteryFill.fillAmount = amount;
            
            if (amount > 0.5f)
            {
                _batteryFill.color = _highColor;
            }
            else if (amount > 0.25f)
            {
                _batteryFill.color = _mediumColor;
            }
            else
            {
                _batteryFill.color = _lowColor;
            }
        }
    }
}
