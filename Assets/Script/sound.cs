using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// This class manages the game's sound effects and background music.
/// </summary>
public class sound : MonoBehaviour
{
    /// <summary>
    /// The audio source for the background music.
    /// </summary>
    public AudioSource backgroundMusic;

    /// <summary>
    /// The audio source for the coin collection sound.
    /// </summary>
    public AudioSource coinsound;

    /// <summary>
    /// The audio source for the sword attack sound.
    /// </summary>
    public AudioSource sword;

    /// <summary>
    /// Plays the coin collection sound.
    /// </summary>
    public void Coinsound()
    {
        coinsound.Play();
    }

    /// <summary>
    /// Plays the background music.
    /// </summary>
    public void backgroundmusic()
    {
        backgroundMusic.Play();
    }

    /// <summary>
    /// Plays the sword attack sound.
    /// </summary>
    public void Sword()
    {
        sword.Play();
    }
}
