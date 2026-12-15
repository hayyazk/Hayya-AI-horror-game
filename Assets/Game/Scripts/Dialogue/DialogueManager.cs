using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    private Dictionary<int, string[]> _dialogueLines = new Dictionary<int, string[]>
    {
        {1, new string[] {"I can't believe I accidentally left my backpack in here. Gotta get it back before the morning crew finds it."}},
        {2, new string[] {"Just another hallucination..."}},
        {3, new string[] {"These weren't closed before, much less locked.", "Keys should be in the janitor's closet, by the classroom."}},
        {4, new string[] {
            "Look. I-I get it. You were trying to warn me.", 
            "But I can't hide here all night. Or else I'll end up... like you.",
            "I'm sorry it happened to you. I'm sorry that we're both in this stupid school.",
            "I don't know what to do here. So if you could help, that would be nice.",
            "<i>...bring him to me.</i>"
            }
        }
    };
    
    private Dictionary<int, string[]> _dialogueAudios = new Dictionary<int, string[]>
    {
        {1, new string[] {"dialogue_001"}},
        {2, new string[] {"dialogue_002"}},
        {3, new string[] {"dialogue_003", "dialogue_004"}},
        {4, new string[] {
            "dialogue_005", 
            "dialogue_006",
            "dialogue_007",
            "dialogue_008",
            "dialogue_009"
            }
        }
    };

    private static DialogueManager _instance;
    public static DialogueManager Instance => _instance;

    public void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public void StartDialogue(int dialogue_id)
    {
        StartCoroutine(DialogueSequence(dialogue_id));
    }

    public IEnumerator DialogueSequence(int dialogue_id)
    {
        string[] lines = _dialogueLines[dialogue_id];
        string[] audio = _dialogueAudios[dialogue_id];

        for (int i = 0; i < lines.Length; i++)
        {
            HUDManager.Instance.DialogueUI.SetText(lines[i]);
            HUDManager.Instance.DialogueUI.SetAudio(audio[i]);
            HUDManager.Instance.DialogueUI.SetVisisble(true);

            HUDManager.Instance.DialogueUI.DialogueAudio.Play();
            yield return new WaitWhile(() => HUDManager.Instance.DialogueUI.DialogueAudio.isPlaying);

            HUDManager.Instance.DialogueUI.SetVisisble(false);
        }
    }
}
