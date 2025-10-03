using UnityEngine;
using UnityEngine.SceneManagement;

public class SnakeUiManager : MonoBehaviour
{
    public GameObject gamepanel;
    public GameObject mainpanel;

    public PlayerPice bluePP;
    public PlayerPice greenPP;
    public PlayerPice redPP;
    public PlayerPice yelPP;

    public GameObject BlueRPLace;
    public GameObject greenRPLace;
    public GameObject redRPLace;
    public GameObject yelRPLace;

    public void Game2Player()
    {
        GameManager.gmm.TotalPlayerCanPlay = 2;
        mainpanel.SetActive(false);
        gamepanel.SetActive(true);
        redPP.gameObject.SetActive(false);
        greenPP.gameObject.SetActive(false);
        redRPLace.SetActive(false);
        greenRPLace.SetActive(false);

        // Audio: Game panel activated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelActivated();
        }
    }

    public void Game3Player()
    {
        GameManager.gmm.TotalPlayerCanPlay = 3;
        mainpanel.SetActive(false);
        gamepanel.SetActive(true);
        yelPP.gameObject.SetActive(false);
        yelRPLace.SetActive(false);

        // Audio: Game panel activated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelActivated();
        }
    }

    public void Game4Player()
    {
        GameManager.gmm.TotalPlayerCanPlay = 4;
        mainpanel.SetActive(false);
        gamepanel.SetActive(true);

        // Audio: Game panel activated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelActivated();
        }
    }

    public void back()
    {
        // Audio: Game panel deactivated (going back to start scene)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelDeactivated();
        }

        SceneManager.LoadScene("start");
    }
}
