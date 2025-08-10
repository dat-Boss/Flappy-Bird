using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText; // UI Text to display the score

    public GameObject gameOverScreen; // Reference to the Game Over screen

    [ContextMenu("Inscrease Score")]
    public void AddScore(int scoreToAdd)
    {
        playerScore += scoreToAdd; // Increase the player's score by the specified amount
        scoreText.text = playerScore.ToString(); // Update the score text in the UI
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene to restart the game
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true); // Activate the Game Over screen
    }
}
