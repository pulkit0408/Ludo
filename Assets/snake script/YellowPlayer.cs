using UnityEngine;

public class YellowPlayer : PlayerPice
{
    public void OnMouseDown()
    {
        if (GameManager.gmm.rolingDice != null)
        {
            if (!IsReady)
            {
                // CHANGED: Allow player to start with any number, not just 6
                if (GameManager.gmm.rolingDice == Dice && GameManager.gmm.numStepsToMove > 0)
                {
                    GameManager.gmm.yellowOutPlayer += 1;
                    makePlayerReadyToMove();
                    // Move the remaining steps after getting ready
                    moveSteps();
                    return;
                }
            }
            if (GameManager.gmm.rolingDice == Dice && IsReady)
            {
                moveSteps();
            }
        }
    }
}