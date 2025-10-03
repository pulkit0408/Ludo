using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class pathPoint : MonoBehaviour
{
    public pathParent pathParent;
    public List<playerPice> playerpiceList = new List<playerPice>();

    public pathPoint[] pathPointsToMoveOn;
    Coroutine playerMovement;
    private void Start()
    {
        pathParent = GetComponentInParent<pathParent>();
    }

    public bool AddPlayerPice(playerPice playerPice)
    {
        if (this.name == "path point (52)")
        {
            AddPlayer(playerPice);
            completed(playerPice);
            return false;

        }
        if (!pathParent.safePoints.Contains(this)) // Not a safe point
        {
            if (playerpiceList.Count == 1) // Only 1 piece is here
            {
                string prevColor = playerpiceList[0].name.Split(' ')[0].ToLower();
                string curColor = playerPice.name.Split(' ')[0].ToLower();

                if (prevColor != curColor) // Different player
                {
                    // Send opponent back to start
                    playerpiceList[0].isReady = false;
                    playerMovement = StartCoroutine(revertOnStart(playerpiceList[0]));
                    playerpiceList[0].numofStepsAllreadyMove = 0;

                    // Remove opponent and place our piece
                    RemovePlayerPice(playerpiceList[0]);
                    playerpiceList.Add(playerPice);

                    return false; // Stop here, no dice transfer yet
                }
            }
        }


        AddPlayer(playerPice);
        return true;
    }
    IEnumerator revertOnStart(playerPice playerPice)
    {
        // Audio: Play piece killed sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceKilled();
        }

        if (playerPice.name.Contains("blue"))
        {
            gameManager.gm.blueOutPlayer -= 1;
            pathPointsToMoveOn = pathParent.BluePath;
        }
        else if (playerPice.name.Contains("red"))
        {
            gameManager.gm.redOutPlayer -= 1;
            pathPointsToMoveOn = pathParent.RedPath;
        }
        else if (playerPice.name.Contains("green"))
        {
            gameManager.gm.greenOutPlayer -= 1;
            pathPointsToMoveOn = pathParent.GreenPath;
        }
        else
        {

            gameManager.gm.yellowOutPlayer -= 1;
            pathPointsToMoveOn = pathParent.YellowPath;
        }
        for (int i = playerPice.numofStepsAllreadyMove - 1; i >= 00; i--)
        {
            playerPice.transform.position = pathPointsToMoveOn[i].transform.position;
            yield return new WaitForSeconds(0.02f);
        }

        playerPice.transform.position = pathParent.BasePoint[basepointPosition(playerPice.name)].transform.position;

        if (playerMovement != null)
        {
            StopCoroutine("revertOnStart");
        }
    }
    void completed(playerPice playerPice)
    {
        // Audio: Play piece completed sound when reaching path point (52)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceCompleted();
        }

        playerPice.SetCompleted();
        int totalCompletePlayer = 0;
        string color = "";

        if (playerPice.name.Contains("blue"))
        {
            gameManager.gm.blueOutPlayer -= 1;
            totalCompletePlayer = ++gameManager.gm.blueCompletePlayer;
            color = "blue";
        }
        else if (playerPice.name.Contains("red"))
        {
            gameManager.gm.redOutPlayer -= 1;
            totalCompletePlayer = ++gameManager.gm.redCompletePlayer;
            color = "red";
        }
        else if (playerPice.name.Contains("green"))
        {
            gameManager.gm.greenOutPlayer -= 1;
            totalCompletePlayer = ++gameManager.gm.greenCompletePlayer;
            color = "green";
        }
        else
        {
            gameManager.gm.yellowOutPlayer -= 1;
            totalCompletePlayer = ++gameManager.gm.yellowCompletePlayer;
            color = "yellow";
        }

        if (gameManager.gm.numOfStepsToMove == 6 && !gameManager.gm.HasMovablePlayer(color))
        {
            gameManager.gm.canDiceTransfer = true;
            gameManager.gm.rolingDiceTransfer();
        }










        if (totalCompletePlayer == 4)
        {
            gameManager.gm.ShowWinUI(color);
        }






    }



    int basepointPosition(string name)
    {
        for (int i = 0; i <= pathParent.BasePoint.Length; i++)
        {
            if ((pathParent.BasePoint[i].name == name))
            {
                return i;
            }
        }
        return -1;
    }




    public void AddPlayer(playerPice playerPice)
    {
        playerpiceList.Add(playerPice);
        RescaleAndRepositionAllPlayerpice();
    }
    public void RemovePlayerPice(playerPice playerPice)
    {
        if (playerpiceList.Contains(playerPice))
        {
            playerpiceList.Remove(playerPice);
            RescaleAndRepositionAllPlayerpice();
        }
    }

    public void RescaleAndRepositionAllPlayerpice()
    {
        int placCount = playerpiceList.Count;

        if (placCount == 0) return; // Nothing to rescale or reposition

        float scale = pathParent.scales[placCount - 1];
        float offset = pathParent.positionDifference[placCount - 1] * 1.5f;

        int SpriteLayer = 0;

        for (int i = 0; i < placCount; i++)
        {
            Vector3 offsetPos = Vector3.zero;

            switch (placCount)
            {
                case 1:
                    offsetPos = Vector3.zero;
                    break;

                case 2:
                    offsetPos = new Vector3((i == 0 ? -1 : 1) * offset, 0, 0);
                    break;

                case 3:
                    if (i == 0) offsetPos = new Vector3(-offset, 0, 0);
                    else if (i == 1) offsetPos = new Vector3(offset, 0, 0);
                    else offsetPos = new Vector3(0, offset, 0);
                    break;

                case 4:
                    if (i == 0) offsetPos = new Vector3(-offset, 0, 0);
                    else if (i == 1) offsetPos = new Vector3(offset, 0, 0);
                    else if (i == 2) offsetPos = new Vector3(0, offset, 0);
                    else offsetPos = new Vector3(0, -offset, 0);
                    break;

                default:
                    float angleStep = 360f / placCount;
                    float radius = offset;
                    float angle = i * angleStep * Mathf.Deg2Rad;
                    offsetPos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
                    break;
            }

            playerpiceList[i].transform.localScale = new Vector3(scale, scale, 1f);
            playerpiceList[i].transform.position = transform.position + offsetPos;
            playerpiceList[i].GetComponentInChildren<SpriteRenderer>().sortingOrder = SpriteLayer++;
        }
    }


}


