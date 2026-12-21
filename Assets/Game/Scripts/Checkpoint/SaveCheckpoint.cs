using UnityEngine;

public class SaveCheckpoint : MonoBehaviour
{
    [SerializeField] private PlayerCharacter player;
    public void Save()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.SaveCheckpoint(
                player.gameObject.transform.position,
                player.Flashlight.HasFlashlight,
                player.Flashlight.BatteryLevel
            );
        }
    }
}
