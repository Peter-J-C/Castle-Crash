
using UnityEngine;

public class ResetButton : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collider Enter");
        // Only activate when touched by the player's controller.
        if (other.CompareTag("Player")){
            GameManager.Instance.ResetGame();
            Debug.Log("Game reset!");
        }
    }
}




