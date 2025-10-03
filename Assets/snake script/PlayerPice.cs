using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerPice : MonoBehaviour
{
    public bool moveNow;
    public bool IsReady;
    public int numOfStepsToMove;
    public int numOfStepsAlreadyMove;

    public PathObjectParent pathParent;
    public RollingDice Dice;
    Coroutine MovePlayer;

    public SpathPoint previousPathPoint;
    public SpathPoint currentPathPoint;

    [System.Obsolete]
    private void Awake()
    {
        pathParent = FindObjectOfType<PathObjectParent>();
    }
    public void makePlayerReadyToMove()
    {
        // Audio: Play piece from start sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceFromStart();
        }
        IsReady = true;
        transform.position = pathParent.commenPathPoint[0].transform.position;
        numOfStepsAlreadyMove = 0; // CHANGED: Start from 0 so first move goes to position equal to dice number
        previousPathPoint = pathParent.commenPathPoint[0];
        currentPathPoint = pathParent.commenPathPoint[0];
        GameManager.gmm.AddPathPoint(currentPathPoint);
        currentPathPoint.AddPlayerPices(this);

        GameManager.gmm.canDiceRoll = true;
        GameManager.gmm.transferDice = false;
        GameManager.gmm.selfDice = true;
        GameManager.gmm.RolingDiceManager();
    }
    public void moveSteps()
    {
        MovePlayer = StartCoroutine(MoveSteps_Enum());
    }
    IEnumerator MoveSteps_Enum()
    {
        numOfStepsToMove = GameManager.gmm.numStepsToMove;

        // FIX 1: Check if movement is possible before starting
        if (!isSpathAvailableToMove(numOfStepsToMove, numOfStepsAlreadyMove))
        {
            // Can't move - transfer dice
            if (GameManager.gmm.numStepsToMove != 6)
            {
                GameManager.gmm.selfDice = false;
                GameManager.gmm.transferDice = true;
            }
            else
            {
                GameManager.gmm.selfDice = false;
                GameManager.gmm.transferDice = true;
            }
            GameManager.gmm.numStepsToMove = 0;
            GameManager.gmm.RolingDiceManager();
            yield break; // Exit coroutine
        }

        for (int i = numOfStepsAlreadyMove; i < (numOfStepsAlreadyMove + numOfStepsToMove); i++)
        {
            if (isSpathAvailableToMove(numOfStepsToMove, numOfStepsAlreadyMove))
            {
                // Audio: Play movement sound for each step
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayPlayerMovement();
                }
                transform.position = pathParent.commenPathPoint[i].transform.position;
                yield return new WaitForSeconds(0.25f);
            }
        }
        if (isSpathAvailableToMove(numOfStepsToMove, numOfStepsAlreadyMove))
        {

            numOfStepsAlreadyMove += numOfStepsToMove;



            GameManager.gmm.RemovePathPoint(previousPathPoint);
            previousPathPoint.RemovePlayerPices(this);
            currentPathPoint = pathParent.commenPathPoint[numOfStepsAlreadyMove - 1];

            GameManager.gmm.AddPathPoint(currentPathPoint);
            currentPathPoint.AddPlayerPices(this);
            previousPathPoint = currentPathPoint;
            // Check for win condition (reached path point 100)
            if (numOfStepsAlreadyMove >= 100)
            {
                CheckWinCondition();
            }
            if (GameManager.gmm.numStepsToMove != 6)
            {
                GameManager.gmm.selfDice = false;
                GameManager.gmm.transferDice = true;
            }
            else
            {
                GameManager.gmm.selfDice = true;
                GameManager.gmm.transferDice = false;
            }
            GameManager.gmm.numStepsToMove = 0;

        }
        GameManager.gmm.RolingDiceManager();
        if (MovePlayer != null)
        {
            StopCoroutine(MoveSteps_Enum());
        }

    }
    private void CheckWinCondition()
    {
        string playerColor = GetPlayerColor();
        if (!string.IsNullOrEmpty(playerColor))
        {
            GameManager.gmm.ShowWinUI(playerColor);
        }
    }

    private string GetPlayerColor()
    {
        if (this is BluePlayer) return "blue";
        else if (this is RedPlayer) return "red";
        else if (this is GreenPlayer) return "green";
        else if (this is YellowPlayer) return "yellow";
        return "";
    }
    bool isSpathAvailableToMove(int noOstepsTomove, int NoofStepsAlrdMove)
    {
        if (noOstepsTomove == 0)
        {
            return false;
        }
        int LeftNoOfPath = 100 - NoofStepsAlrdMove;
        if (LeftNoOfPath >= noOstepsTomove)
        {
            return true;
        }
        else
        {
            return false;
        }

    }

}