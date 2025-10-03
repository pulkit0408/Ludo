using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class gameManager : MonoBehaviour
{
    public static gameManager gm;
    public int numOfStepsToMove;
    public RolingDice rolingDice;
    public bool canPlayerMove = true;

    List<pathPoint> playerPathPointList = new List<pathPoint>();
    public bool canDiceRoll = true;
    public bool canDiceTransfer = false;
    public List<RolingDice> rolingDices;

    public int blueOutPlayer;
    public int redOutPlayer;
    public int greenOutPlayer;
    public int yellowOutPlayer;

    public int blueCompletePlayer;
    public int redCompletePlayer;
    public int greenCompletePlayer;
    public int yellowCompletePlayer;

    public List<GameObject> PlayerHomes;
    public int totalPlayerCanPlay;
    public int totalSix;

    public GameObject winnerPanel;
    public GameObject blueWinImage;
    public GameObject redWinImage;
    public GameObject greenWinImage;
    public GameObject yellowWinImage;

    public List<playerPice> bluePlayer;
    public List<playerPice> redPlayer;
    public List<playerPice> greenPlayer;
    public List<playerPice> yellowPlayer;



    private void Awake()
    {
        gm = this;
    }

    public void AddPathPoint(pathPoint pathpoint)
    {
        playerPathPointList.Add(pathpoint);
    }
    public void RemovePathPoint(pathPoint pathpoint)
    {
        if (playerPathPointList.Contains(pathpoint))
        {
            playerPathPointList.Remove(pathpoint);
        }
    }

    public void rolingDiceTransfer()
    {

        if (canDiceTransfer)
        {
            gameManager.gm.totalSix = 0;
            transferRolingDice();

        }
        else
        {
            if (totalPlayerCanPlay == 1)
            {
                if (rolingDice = rolingDices[2])
                {
                    Invoke("roll", 0.6f);
                }
            }
        }
        canDiceRoll = true;
        canDiceTransfer = false;


    }
    void roll()
    {
        foreach (var dice in rolingDices)
        {
            if (dice.gameObject.activeInHierarchy)
            {
                // Check if it's the computer dice before rolling
                if (dice == rolingDices[2])
                {
                    dice.autoRoll();
                }
                break;
            }
        }
    }

    void transferRolingDice()
    {
        if (totalPlayerCanPlay == 1)
        {
            if (rolingDice == rolingDices[0])
            {
                rolingDices[0].gameObject.SetActive(false);
                rolingDices[2].gameObject.SetActive(true);
                Invoke("roll", 0.6f);

            }
            else
            {
                rolingDices[2].gameObject.SetActive(false);
                rolingDices[0].gameObject.SetActive(true);

            }
        }
        else if (totalPlayerCanPlay == 2)
        {
            if (rolingDice == rolingDices[0])
            {
                rolingDices[0].gameObject.SetActive(false);
                rolingDices[2].gameObject.SetActive(true);
            }
            else
            {
                rolingDices[2].gameObject.SetActive(false);
                rolingDices[0].gameObject.SetActive(true);

            }
        }
        else if (totalPlayerCanPlay == 3)
        {
            int nextDice;
            for (int i = 0; i < 3; i++)
            {
                if (i == (2)) { nextDice = 0; } else { nextDice = i + 1; }
                if (rolingDice == rolingDices[i])
                {
                    rolingDices[i].gameObject.SetActive(false);
                    rolingDices[nextDice].gameObject.SetActive(true);
                }
            }
        }
        else if (totalPlayerCanPlay == 4)
        {
            int nextDice;
            for (int i = 0; i < rolingDices.Count; i++)
            {
                if (i == (rolingDices.Count - 1)) { nextDice = 0; } else { nextDice = i + 1; }
                if (rolingDice == rolingDices[i])
                {
                    rolingDices[i].gameObject.SetActive(false);
                    rolingDices[nextDice].gameObject.SetActive(true);
                }
            }
        }

    }

    public bool HasMovablePlayer(string color)
    {
        foreach (GameObject home in PlayerHomes)
        {
            foreach (playerPice piece in home.GetComponentsInChildren<playerPice>())
            {
                if (piece.name.Contains(color) && piece.isReady)
                {
                    return true;
                }
            }
        }
        return false;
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
        UnityEngine.SceneManagement.SceneManager.LoadScene("start"); // Replace with your actual home scene name
    }


}

