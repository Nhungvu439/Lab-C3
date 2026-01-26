using UnityEngine;

public class GameOver : MonoBehaviour
{
    public void ShowGameOver(int health)
    {
        if (health <= 0)
        {
            gameObject.SetActive(true);
            Debug.Log("GAME OVER");
        }
    }
}
