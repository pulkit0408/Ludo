using UnityEngine;

public class redPlayer : playerPice
{
    RolingDice redRolingDice;
    void Start()
    {
        redRolingDice = GetComponentInParent<redhome>().rolingDice;
    }

    public void OnMouseDown()
    {
        // FIXED: Don't allow clicking on completed pieces
        if (isCompleted) return;

        if (gameManager.gm.rolingDice != null)
        {
            if (!isReady)
            {
                if (gameManager.gm.rolingDice == redRolingDice && gameManager.gm.numOfStepsToMove == 6 && gameManager.gm.canPlayerMove)
                {
                    MakePlayerReadyToMove(paathParent.RedPath);
                    gameManager.gm.numOfStepsToMove = 0;
                    gameManager.gm.redOutPlayer += 1;
                    return;
                }
            }
            if (gameManager.gm.rolingDice == redRolingDice && isReady && gameManager.gm.canPlayerMove)
            {
                // FIXED: Only allow move if piece can actually move with current dice number
                if (isPathPointAvailableToMove(gameManager.gm.numOfStepsToMove, numofStepsAllreadyMove, paathParent.RedPath))
                {
                    gameManager.gm.canPlayerMove = false;
                    MovePlayer(paathParent.RedPath);
                }
                // If piece can't move, do nothing (don't change any game state)
            }
        }
    }
}