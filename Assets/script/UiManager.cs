using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public GameObject gamepanel;
    public GameObject mainpanel;

    public void VsCom()
    {
        gameManager.gm.totalPlayerCanPlay = 1;
        mainpanel.SetActive(false);
        gamepanel.SetActive(true);
        gameManager.gm.PlayerHomes[1].SetActive(false);
        gameManager.gm.PlayerHomes[3].SetActive(false);

        // Audio: Game panel activated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelActivated();
        }
    }

    public void Game2Player()
    {
        gameManager.gm.totalPlayerCanPlay = 2;
        mainpanel.SetActive(false);
        gamepanel.SetActive(true);
        gameManager.gm.PlayerHomes[1].SetActive(false);
        gameManager.gm.PlayerHomes[3].SetActive(false);

        // Audio: Game panel activated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelActivated();
        }
    }

    public void Game3Player()
    {
        gameManager.gm.totalPlayerCanPlay = 3;
        mainpanel.SetActive(false);
        gamepanel.SetActive(true);
        gameManager.gm.PlayerHomes[3].SetActive(false);

        // Audio: Game panel activated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelActivated();
        }
    }

    public void Game4Player()
    {
        gameManager.gm.totalPlayerCanPlay = 4;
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
