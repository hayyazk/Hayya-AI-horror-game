using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryButton : MonoBehaviour
{
    public void Retry()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.RetryFromCheckpoint();
            return;
        }

        SceneManager.LoadScene("School");
    }
}
