using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameOverTrigger : MonoBehaviour
{
    public GameObject gameOverButton;
    public Button quitButton;


    void Start()
    {
        // Hide button at the start
        if (gameOverButton != null)
            gameOverButton.SetActive(false);
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the enemy touched the player
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Game Over! Player hit by enemy.");

            if (gameOverButton != null)
                gameOverButton.SetActive(true); // ✅ show the button

            Time.timeScale = 0f; // ✅ freeze the game
        }
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // unfreeze the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
