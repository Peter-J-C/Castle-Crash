using UnityEngine;

public class ResetButton : MonoBehaviour
{
    public void Press()
    {
        if (GameManager.Instance != null) GameManager.Instance.ResetGame();
    }
}
