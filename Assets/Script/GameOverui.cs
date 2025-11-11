using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// This class manages the game over UI, providing options to return to the main menu or retry the level.
/// </summary>
public class GameOverui : MonoBehaviour
{
    /// <summary>
    /// Loads the main menu scene.
    /// </summary>
    public void Menu()
    {
        Debug.Log("Menu");
        SceneManager.LoadScene("Menu");
    }

    /// <summary>
    /// Reloads the current scene to allow the player to retry.
    /// </summary>
    public void Retry()
    {
        Debug.Log("Retry");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
