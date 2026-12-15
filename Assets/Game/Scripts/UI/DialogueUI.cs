using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject _uiObject;
    [SerializeField] private TMP_Text _dialogueText;
    [SerializeField] private AudioSource _dialogueAudio;

    public AudioSource DialogueAudio => _dialogueAudio;

    public void SetVisisble(bool value)
    {
        _uiObject?.SetActive(value);
    }
    public void SetText(string text)
    {
        _dialogueText.text = text;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_uiObject.GetComponent<RectTransform>());
        Canvas.ForceUpdateCanvases(); 
    }

    public void SetAudio(string audio_filename)
    {
        _dialogueAudio.clip = Resources.Load<AudioClip>("Audio/Dialogue/" + audio_filename);
    }
}
