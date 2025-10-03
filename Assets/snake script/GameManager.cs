using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gmm;
    public int numStepsToMove;
    public RollingDice rolingDice;

    List<SpathPoint> playerOnPathPointList = new List<SpathPoint>();

    public bool canDiceRoll = true;
    public bool transferDice = false;
    public bool selfDice = true;
    public RollingDice[] manageRollingDice;
    public PlayerPice[] managePlayerPice;

    public int blueOutPlayer;
    public int redOutPlayer;
    public int greenOutPlayer;
    public int yellowOutPlayer;

    public int totalSix;
    public int TotalPlayerCanPlay;
    [Header("Win UI")]
    public GameObject winnerPanel;
    public GameObject blueWinImage;
    public GameObject redWinImage;
    public GameObject greenWinImage;
    public GameObject yellowWinImage;

    private void Awake()
    {
        gmm = this;
    }
    public void AddPathPoint(SpathPoint pathPoint)
    {
        playerOnPathPointList.Add(pathPoint);
    }
    
    public void RemovePathPoint(SpathPoint pathPoint)
    {
        if (playerOnPathPointList.Contains(pathPoint))
        {
            playerOnPathPointList.Remove(pathPoint);
        }
    }
    public void ShowWinUI(string color)
    {
        winnerPanel.SetActive(true);

        // Audio: Play win sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWinSound();
        }

        // Show the correct win image based on color
        blueWinImage.SetActive(color == "blue");
        redWinImage.SetActive(color == "red");
        greenWinImage.SetActive(color == "green");
        yellowWinImage.SetActive(color == "yellow");
    }

    public void GoToHome()
    {
        // Audio: Game panel deactivated
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnGamePanelDeactivated();
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene("start");
    }

    public void RolingDiceManager()
    {
        int nextDice;
        if (GameManager.gmm.transferDice)
        {
            if (GameManager.gmm.TotalPlayerCanPlay == 2)
            {
                if (GameManager.gmm.rolingDice.name== "blueDice") 
                {
                    GameManager.gmm.manageRollingDice[0].gameObject.SetActive(false);
                    GameManager.gmm.manageRollingDice[3].gameObject.SetActive(true);
                }
                else
                {
                    GameManager.gmm.manageRollingDice[3].gameObject.SetActive(false);
                    GameManager.gmm.manageRollingDice[0].gameObject.SetActive(true);
                }
            }
            else if (GameManager.gmm.TotalPlayerCanPlay == 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (i == 2) { nextDice = 0; } else { nextDice = i + 1; }
                    if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[i])
                    {
                        GameManager.gmm.manageRollingDice[i].gameObject.SetActive(false);
                        GameManager.gmm.manageRollingDice[nextDice].gameObject.SetActive(true);

                    }


                }
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    if (i == 3) { nextDice = 0; } else { nextDice = i + 1; }
                    if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[i])
                    {
                        GameManager.gmm.manageRollingDice[i].gameObject.SetActive(false);
                        GameManager.gmm.manageRollingDice[nextDice].gameObject.SetActive(true);

                    }
                    

                }
            }
            GameManager.gmm.canDiceRoll = true;
        }
        else
        {
            if (GameManager.gmm.selfDice)
            {
                GameManager.gmm.canDiceRoll = true;
                GameManager.gmm.selfDice = false;
            }
        }
    }
}
