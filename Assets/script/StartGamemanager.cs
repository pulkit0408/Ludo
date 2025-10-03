using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameButton : MonoBehaviour
{
    
    public void startgame()
    {
        SceneManager.LoadScene("game"); // Replace with your actual scene name
    }
    public void startgameSnakeAndLadder()
    {
        SceneManager.LoadScene("snake"); // Replace with your actual scene name
    }

   
    public void ExitGame()
    {
        
        Application.Quit();

        // For editor testing
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
