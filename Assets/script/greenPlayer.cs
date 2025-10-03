using UnityEngine;

public class greenPlayer : playerPice
{
    RolingDice greenRolingDice;
    void Start()
    {
        greenRolingDice = GetComponentInParent<greenhome>().rolingDice;
    }

    public void OnMouseDown()
    {
        // FIXED: Don't allow clicking on completed pieces
        if (isCompleted) return;

        if (gameManager.gm.rolingDice != null)
        {
            if (!isReady)
            {
                if (gameManager.gm.rolingDice == greenRolingDice && gameManager.gm.numOfStepsToMove == 6 && gameManager.gm.canPlayerMove)
                {
                    MakePlayerReadyToMove(paathParent.GreenPath);
                    gameManager.gm.numOfStepsToMove = 0;
                    gameManager.gm.greenOutPlayer += 1;
                    return;
                }
            }
            if (gameManager.gm.rolingDice == greenRolingDice && isReady && gameManager.gm.canPlayerMove)
            {
                // FIXED: Only allow move if piece can actually move with current dice number
                if (isPathPointAvailableToMove(gameManager.gm.numOfStepsToMove, numofStepsAllreadyMove, paathParent.GreenPath))
                {
                    gameManager.gm.canPlayerMove = false;
                    MovePlayer(paathParent.GreenPath);
                }
                // If piece can't move, do nothing (don't change any game state)
            }
        }
    }
}
