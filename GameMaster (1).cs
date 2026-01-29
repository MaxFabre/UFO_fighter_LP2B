using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public abstract class GameMaster : MonoBehaviour {
    //---------------------------------------------------------------------------------
    // ATTRIBUTES
    //---------------------------------------------------------------------------------
    [SerializeField] protected Canvas gameOverScreen;
    
    public TextMeshPro scoreText;
    
    protected AudioSource refAudioSource;
    [SerializeField] protected AudioClip[] sounds;
    
    protected int score = 0;
    public bool inGame = true;
    
    //---------------------------------------------------------------------------------
    // METHODS
    //---------------------------------------------------------------------------------

    /// <summary>
    /// Return the current score.
    /// </summary>
    public float getScore() {
        return this.score;
    }
    
    /// <summary>
    /// Send the player back to the main menu.
    /// </summary>
    public void goToMenu() {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Menu");
    }
    
    /// <summary>
    /// Reload the game.
    /// </summary>
    public abstract void reload();
    
    /// <summary>
    /// Updating the score and the screen and play sound.
    /// </summary>
    /// <param name="colTag">The tag of the collider.</param>
    public abstract void updateScore(string colTag);
}
