using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [SerializeField] private float _maxStamina = 100;
    [SerializeField] private float _sprintStaminaCost = 20;
    [SerializeField] private float _staminaRegenValue = 20;
    private float _currentStamina;
    [SerializeField] private PlayerCharacterMovement _characterMovement;
    [SerializeField] private AudioSource _breathingAudio;
    
    private Coroutine _stopRegenStaminaCoroutine;
    private bool _isWaitingRegenStamina;
    
    private void Awake()
    {
        _currentStamina = _maxStamina;
    }

    public void CalculateStamina()
    {
        if (_characterMovement.IsSprint)
        {
            if (_stopRegenStaminaCoroutine != null)
            {
                StopCoroutine(_stopRegenStaminaCoroutine);
                _stopRegenStaminaCoroutine = null;
            }
            _isWaitingRegenStamina = false;

            if (_currentStamina > 0)
            {
                _currentStamina -= _sprintStaminaCost * Time.deltaTime; 
            }
            else
            {
                _characterMovement.SetSprint(false);
            }
        }
        else
        {
            if (_currentStamina < _maxStamina)
            {
                _currentStamina += _staminaRegenValue * Time.deltaTime;
            }
            else if (_isWaitingRegenStamina == false)
            {
                _stopRegenStaminaCoroutine = StartCoroutine(StopRegenStaminaWait());
                _isWaitingRegenStamina = true;
            }
        }

        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
        _breathingAudio.volume = 1 - (_currentStamina / _maxStamina);
    }

    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);
        HUDManager.Instance.StaminaUI.SetVisible(false);
    }

    // Update is called once per frame
    private void Update()
    {
        CalculateStamina();
    }
}
