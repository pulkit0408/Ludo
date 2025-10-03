using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RollingDice : MonoBehaviour
{
    public Sprite[] numSpritel;
    public SpriteRenderer numberSpriteHolder;
    public SpriteRenderer rollingDiceAnimation;
    public int numGot;

    // ADDED: Adaptive probability variables
    [SerializeField] private int consecutiveNonSixRolls = 0;
    [SerializeField] private float baseSixChance = 16.67f; // 1/6 = 16.67%
    [SerializeField] private float adaptiveIncrement = 3f; // Increase by 3% each roll
    [SerializeField] private float maxSixChance = 35f; // Cap at 35%
    [SerializeField] private int safetyNetThreshold = 12; // Force 6 after 12 non-6 rolls

    Coroutine generateRandomeNomDice;
    int outPices;
    PlayerPice currentPlayerPice;
    Coroutine MovePlayer;

    public int maxNum;

    public void OnMouseDown()
    {
        generateRandomeNomDice = StartCoroutine(RolingDice());
    }

    IEnumerator RolingDice()
    {
        yield return new WaitForEndOfFrame();
        if (GameManager.gmm.canDiceRoll)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDiceRoll();
            }
            GameManager.gmm.canDiceRoll = false;
            numberSpriteHolder.gameObject.SetActive(false);
            rollingDiceAnimation.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.8f);

            if (GameManager.gmm.totalSix == 2) { GameManager.gmm.totalSix = 0; maxNum = 5; } else { maxNum = 6; }

            // ADDED: Adaptive probability system
            numGot = GetAdaptiveRandomNumber();

            numberSpriteHolder.sprite = numSpritel[numGot];
            numGot += 1;

            // ADDED: Update consecutive roll counter
            if (numGot == 6)
            {
                GameManager.gmm.totalSix += 1;
                consecutiveNonSixRolls = 0; // Reset counter on 6
            }
            else
            {
                consecutiveNonSixRolls++; // Increment for non-6 rolls
            }

            GameManager.gmm.numStepsToMove = numGot;
            GameManager.gmm.rolingDice = this;
            numberSpriteHolder.gameObject.SetActive(true);
            rollingDiceAnimation.gameObject.SetActive(false);

            yield return new WaitForEndOfFrame();

            if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[0]) { outPices = GameManager.gmm.blueOutPlayer; currentPlayerPice = GameManager.gmm.managePlayerPice[0]; }
            else if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[1]) { outPices = GameManager.gmm.redOutPlayer; currentPlayerPice = GameManager.gmm.managePlayerPice[1]; }
            else if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[2]) { outPices = GameManager.gmm.greenOutPlayer; currentPlayerPice = GameManager.gmm.managePlayerPice[2]; }
            else if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[3]) { outPices = GameManager.gmm.yellowOutPlayer; currentPlayerPice = GameManager.gmm.managePlayerPice[3]; }

            // CHANGED: Allow starting with any number, not just 6
            if (outPices == 0)
            {
                // No pieces out yet - player can start with any number
                MakePlayerReadyToMove();
            }
            else if (outPices > 0)
            {
                // Player has pieces out - move normally
                MovePlayer = StartCoroutine(MoveSteps_Enum());
            }
            if (generateRandomeNomDice != null)
            {
                StopCoroutine(RolingDice());
            }
        }
    }

    // ADDED: Adaptive probability system
    private int GetAdaptiveRandomNumber()
    {
        // Safety net: Force 6 after too many non-6 rolls
        if (consecutiveNonSixRolls >= safetyNetThreshold && outPices == 0)
        {
            return 5; // Will become 6 after +1
        }

        // Calculate adaptive probability for rolling 6
        float currentSixChance = baseSixChance + (consecutiveNonSixRolls * adaptiveIncrement);
        currentSixChance = Mathf.Min(currentSixChance, maxSixChance); // Cap at maximum

        // Generate random number with adaptive probability
        float randomValue = Random.Range(0f, 100f);

        if (randomValue < currentSixChance)
        {
            return 5; // Will become 6 after +1
        }
        else
        {
            // Generate 1-5 with equal probability
            return Random.Range(0, maxNum - 1); // 0-4, will become 1-5 after +1
        }
    }

    public void MakePlayerReadyToMove()
    {
        // Audio: Play piece from start sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceFromStart();
        }
        currentPlayerPice.IsReady = true;
        currentPlayerPice.transform.position = currentPlayerPice.pathParent.commenPathPoint[0].transform.position;
        currentPlayerPice.numOfStepsAlreadyMove = 0; // CHANGED: Start from 0 so first move goes to position equal to dice number
        currentPlayerPice.previousPathPoint = currentPlayerPice.pathParent.commenPathPoint[0];
        currentPlayerPice.currentPathPoint = currentPlayerPice.pathParent.commenPathPoint[0];
        GameManager.gmm.AddPathPoint(currentPlayerPice.currentPathPoint);
        currentPlayerPice.currentPathPoint.AddPlayerPices(currentPlayerPice);

        // CHANGED: Don't reset numStepsToMove to 0, let it continue with remaining steps
        outPlayer();

        // Continue moving with remaining steps after placing on board
        if (GameManager.gmm.numStepsToMove > 0)
        {
            MovePlayer = StartCoroutine(MoveSteps_Enum());
        }
        else
        {
            // Handle dice management if no steps left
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
            GameManager.gmm.RolingDiceManager();
        }
    }

    public void outPlayer()
    {
        if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[0]) { GameManager.gmm.blueOutPlayer += 1; }
        else if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[1]) { GameManager.gmm.redOutPlayer += 1; }
        else if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[2]) { GameManager.gmm.greenOutPlayer += 1; }
        else if (GameManager.gmm.rolingDice == GameManager.gmm.manageRollingDice[3]) { GameManager.gmm.yellowOutPlayer += 1; }
    }

    IEnumerator MoveSteps_Enum()
    {
        currentPlayerPice.numOfStepsToMove = GameManager.gmm.numStepsToMove;

        // FIX 1: Check if movement is possible before starting
        if (!isSpathAvailableToMove(currentPlayerPice.numOfStepsToMove, currentPlayerPice.numOfStepsAlreadyMove))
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
            yield return new WaitForSeconds(0.3f);
            GameManager.gmm.RolingDiceManager();
            yield break; // Exit coroutine
        }

        for (int i = currentPlayerPice.numOfStepsAlreadyMove; i < (currentPlayerPice.numOfStepsAlreadyMove + currentPlayerPice.numOfStepsToMove); i++)
        {
            if (isSpathAvailableToMove(currentPlayerPice.numOfStepsToMove, currentPlayerPice.numOfStepsAlreadyMove))
            {
                // Audio: Play movement sound for each step
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayPlayerMovement();
                }
                currentPlayerPice.transform.position = currentPlayerPice.pathParent.commenPathPoint[i].transform.position;
                yield return new WaitForSeconds(0.25f);
            }
        }
        if (isSpathAvailableToMove(currentPlayerPice.numOfStepsToMove, currentPlayerPice.numOfStepsAlreadyMove))
        {
            currentPlayerPice.numOfStepsAlreadyMove += currentPlayerPice.numOfStepsToMove;

            GameManager.gmm.RemovePathPoint(currentPlayerPice.previousPathPoint);
            currentPlayerPice.previousPathPoint.RemovePlayerPices(currentPlayerPice);
            currentPlayerPice.currentPathPoint = currentPlayerPice.pathParent.commenPathPoint[currentPlayerPice.numOfStepsAlreadyMove - 1];

            GameManager.gmm.AddPathPoint(currentPlayerPice.currentPathPoint);
            currentPlayerPice.currentPathPoint.AddPlayerPices(currentPlayerPice);
            currentPlayerPice.previousPathPoint = currentPlayerPice.currentPathPoint;

            // Check for win condition (reached position 100)
            if (currentPlayerPice.numOfStepsAlreadyMove >= 100)
            {
                string playerColor = GetPlayerColor(currentPlayerPice);
                if (!string.IsNullOrEmpty(playerColor))
                {
                    GameManager.gmm.ShowWinUI(playerColor);
                    yield break; // Stop here, game is won
                }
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

            // FIX 2: Handle snake and ladder logic with proper path point management
            int oldPosition = currentPlayerPice.numOfStepsAlreadyMove;
            SnakeAndLadderPoint();

            // If position changed due to snake/ladder, update path point references
            if (oldPosition != currentPlayerPice.numOfStepsAlreadyMove)
            {
                // Remove from old position
                GameManager.gmm.RemovePathPoint(currentPlayerPice.currentPathPoint);
                currentPlayerPice.currentPathPoint.RemovePlayerPices(currentPlayerPice);

                // Add to new position
                currentPlayerPice.currentPathPoint = currentPlayerPice.pathParent.commenPathPoint[currentPlayerPice.numOfStepsAlreadyMove - 1];
                GameManager.gmm.AddPathPoint(currentPlayerPice.currentPathPoint);
                currentPlayerPice.currentPathPoint.AddPlayerPices(currentPlayerPice);
                currentPlayerPice.previousPathPoint = currentPlayerPice.currentPathPoint;
            }

            GameManager.gmm.numStepsToMove = 0;
        }
        yield return new WaitForSeconds(0.3f);
        GameManager.gmm.RolingDiceManager();
        if (MovePlayer != null)
        {
            StopCoroutine(MoveSteps_Enum());
        }
    }

    private string GetPlayerColor(PlayerPice piece)
    {
        if (piece is BluePlayer) return "blue";
        else if (piece is RedPlayer) return "red";
        else if (piece is GreenPlayer) return "green";
        else if (piece is YellowPlayer) return "yellow";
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

    public void SnakeAndLadderPoint()
    {
        int[] snakeandladderennerPoint = { 3, 10, 16, 27, 31, 47, 56, 61, 63, 66, 72, 97 };
        int[] snakeandladderoutterPoint = { 39, 12, 13, 53, 4, 25, 84, 99, 60, 52, 90, 75 };
        if (snakeandladderennerPoint.Contains(currentPlayerPice.numOfStepsAlreadyMove))
        {
            int index = System.Array.IndexOf(snakeandladderennerPoint, currentPlayerPice.numOfStepsAlreadyMove);
            currentPlayerPice.numOfStepsAlreadyMove = snakeandladderoutterPoint[index];
            currentPlayerPice.transform.position = currentPlayerPice.pathParent.commenPathPoint[currentPlayerPice.numOfStepsAlreadyMove - 1].transform.position;
        }
    }
}