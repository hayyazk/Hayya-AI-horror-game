using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public bool HasCheckpoint { get; private set;}
    public Vector3 CheckpointPosition { get; private set; }
    public bool HasFlashlight { get; private set; }
    public float FlashlightBattery { get; private set; }

    public static CheckpointManager Instance { get; private set; }
    
    private bool pendingRestore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "School" || !pendingRestore || !HasCheckpoint)
        {
            return;
        }

        pendingRestore = false;
        StartCoroutine(RestorePlayerNextFrame());
    }

    private IEnumerator RestorePlayerNextFrame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = CheckpointPosition;

        yield return null;

        PlayerCharacter character = player.GetComponent<PlayerCharacter>();

        if (HasFlashlight)
        {
            GameObject flashlight = GameObject.FindGameObjectWithTag("Flashlight");
            flashlight.GetComponent<Item>().Pickup(character);
            character.Flashlight.ApplyBatteryLevel(FlashlightBattery);
        }
    }

    public void SaveCheckpoint(Vector3 checkpointPosition, bool hasFlashlight, float flashlightBattery)
    {
        HasCheckpoint = true;
        CheckpointPosition = checkpointPosition;
        HasFlashlight = hasFlashlight;
        FlashlightBattery = flashlightBattery;
    }

    public void ClearCheckpoint()
    {
        HasCheckpoint = false;
    }

    public void RetryFromCheckpoint()
    {
        pendingRestore = HasCheckpoint;
        SceneManager.LoadScene("School");
    }
}
