using System.Collections;
using UnityEngine;

public class bluePlayer : playerPice
{
    RolingDice blueRolingDice;
    void Start()
    {
        blueRolingDice = GetComponentInParent<bluehome>().rolingDice;
    }

    public void OnMouseDown()
    {
        // FIXED: Don't allow clicking on completed pieces
        if (isCompleted) return;

        if (gameManager.gm.rolingDice != null)
        {
            if (!isReady)
            {
                if (gameManager.gm.rolingDice == blueRolingDice && gameManager.gm.numOfStepsToMove == 6 && gameManager.gm.canPlayerMove)
                {
                    MakePlayerReadyToMove(paathParent.BluePath);
                    gameManager.gm.numOfStepsToMove = 0;
                    gameManager.gm.blueOutPlayer += 1;
                    return;
                }
            }
            if (gameManager.gm.rolingDice == blueRolingDice && isReady && gameManager.gm.canPlayerMove)
            {
                // FIXED: Only allow move if piece can actually move with current dice number
                if (isPathPointAvailableToMove(gameManager.gm.numOfStepsToMove, numofStepsAllreadyMove, paathParent.BluePath))
                {
                    gameManager.gm.canPlayerMove = false;
                    MovePlayer(paathParent.BluePath);
                }
                // If piece can't move, do nothing (don't change any game state)
            }
        }
    }
}