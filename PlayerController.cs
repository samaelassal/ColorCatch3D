using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private int count;
    private int totalPickups;
    private float movementX;
    private float movementY;
    private bool isGameOver = false;
    private bool hasWon = false;

    public float speed = 10f;
    public TMP_Text countText;
    public TMP_Text resultText;        // Shows "You Win!" or "Game Over!"
    public GameObject endPanel;        // The GUI panel containing result text + buttons
    public Button playAgainButton;
    public Button quitButton;

    public AudioSource sfxAudioSource;
    public AudioClip pickUpSFX;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        totalPickups = GameObject.FindGameObjectsWithTag("PickUp").Length;
        SetCountText();

        // Hide GUI at start
        if (endPanel != null)
            endPanel.SetActive(false);

        // Hide result text at start
        if (resultText != null)
            resultText.gameObject.SetActive(false);

        // Add button functions
        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(RestartGame);
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    void OnMove(InputValue movementValue)
    {
        if (isGameOver) return;

        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        if (isGameOver) return;

        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isGameOver) return;

        // ✅ Collect pickups
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            if (sfxAudioSource != null && pickUpSFX != null)
                sfxAudioSource.PlayOneShot(pickUpSFX);

            count++;
            SetCountText();
        }

        // ❌ Enemy collision
        else if (other.gameObject.CompareTag("ENEMY"))
        {
            ShowEndScreen(false); // Lose condition
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        if (count >= totalPickups && !isGameOver)
        {
            hasWon = true;
            ShowEndScreen(true); // Win condition
        }
    }

    void ShowEndScreen(bool won)
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = won ? "YOU WIN!" : "GAME OVER!";
            resultText.color = won ? Color.green : Color.red;
        }

        if (endPanel != null)
            endPanel.SetActive(true);
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
