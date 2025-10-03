using UnityEngine;

public class yelloPlayer : playerPice
{
    RolingDice yelloRolingDice;
    void Start()
    {
        yelloRolingDice = GetComponentInParent<yellohome>().rolingDice;
    }

    public void OnMouseDown()
    {
        // FIXED: Don't allow clicking on completed pieces
        if (isCompleted) return;

        if (gameManager.gm.rolingDice != null)
        {
            if (!isReady)
            {
                if (gameManager.gm.rolingDice == yelloRolingDice && gameManager.gm.numOfStepsToMove == 6 && gameManager.gm.canPlayerMove)
                {
                    MakePlayerReadyToMove(paathParent.YellowPath);
                    gameManager.gm.numOfStepsToMove = 0;
                    gameManager.gm.yellowOutPlayer += 1;
                    return;
                }
            }
            if (gameManager.gm.rolingDice == yelloRolingDice && isReady && gameManager.gm.canPlayerMove)
            {
                // FIXED: Only allow move if piece can actually move with current dice number
                if (isPathPointAvailableToMove(gameManager.gm.numOfStepsToMove, numofStepsAllreadyMove, paathParent.YellowPath))
                {
                    gameManager.gm.canPlayerMove = false;
                    MovePlayer(paathParent.YellowPath);
                }
                // If piece can't move, do nothing (don't change any game state)
            }
        }
    }
}
