using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// This class handles scene transitions, such as starting the game, quitting, and returning to the menu.
/// </summary>
public class scenemanagment : MonoBehaviour
{
    /// <summary>
    /// Starts the game by loading the first level.
    /// </summary>
    public void play()
    {
        SceneManager.LoadScene(1);
    }

    /// <summary>
    /// Exits the application.
    /// </summary>
    public void exit()
    {
        Debug.Log("Exit");
        Application.Quit();
    }

    /// <summary>
    /// Placeholder for a method that returns to the main menu.
    /// </summary>
    public void Menu()
    {
    }

    /// <summary>
    /// Placeholder for a method that proceeds to the next level.
    /// </summary>
    public void NextBtn()
    {
    }
}
