using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RolingDice : MonoBehaviour
{
    [SerializeField] Sprite[] numberSprits;
    [SerializeField] SpriteRenderer numberSpriteHolder;
    [SerializeField] SpriteRenderer rolingDiceAnimation;
    [SerializeField] int numberGot;
    Coroutine generateRandomNumberDice;

    // ADDED: Adaptive probability tracking
    private int consecutiveNonSix = 0;
    private const int SAFETY_NET_THRESHOLD = 7; // Force 6 after this many non-6 rolls
    private const float BASE_SIX_CHANCE = 16.67f; // 1/6 = 16.67%
    private const float CHANCE_INCREMENT = 5f; // +3% per non-6 roll
    private const float MAX_SIX_CHANCE = 33f; // Cap at 35%

    private void OnMouseDown()
    {
        generateRandomNumberDice = StartCoroutine(rolingDice());
    }

    public void autoRoll()
    {
        generateRandomNumberDice = StartCoroutine(rolingDice());
    }

    IEnumerator rolingDice()
    {
        yield return new WaitForEndOfFrame();
        if (gameManager.gm.canDiceRoll)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDiceRoll();
            }
            gameManager.gm.canDiceRoll = false;
            numberSpriteHolder.gameObject.SetActive(false);
            rolingDiceAnimation.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.8f);

            int maxnum = 6;
            if (gameManager.gm.totalSix == 2)
            {
                maxnum = 5;
                gameManager.gm.totalSix = 0;
            }

            // IMPROVED: Adaptive probability system
            numberGot = GetAdaptiveRandomNumber(maxnum);

            if (numberGot == 5) // This is index 5, which represents 6
            {
                gameManager.gm.totalSix += 1;
                consecutiveNonSix = 0; // Reset counter when 6 is rolled
            }
            else
            {
                consecutiveNonSix++; // Increment counter for non-6 rolls
            }

            numberSpriteHolder.sprite = numberSprits[numberGot];
            numberGot++;
            gameManager.gm.numOfStepsToMove = numberGot;
            gameManager.gm.rolingDice = this;
            numberSpriteHolder.gameObject.SetActive(true);
            rolingDiceAnimation.gameObject.SetActive(false);
            outPlayers();

            if (playerCanMove())
            {
                // Check if this is computer player (in 1-player mode, computer is rolingDices[2])
                bool isComputerTurn = (gameManager.gm.totalPlayerCanPlay == 1 && gameManager.gm.rolingDice == gameManager.gm.rolingDices[2]);

                // PRIORITY: If rolled 6, check if we can bring out a new piece first
                if (gameManager.gm.numOfStepsToMove == 6 && outPlayer < 4)
                {
                    // Check if there are pieces that can come out
                    bool canBringOutNewPiece = false;
                    for (int i = 0; i < playerPices.Count; i++)
                    {
                        if (!playerPices[i].isReady && !playerPices[i].isCompleted)
                        {
                            canBringOutNewPiece = true;
                            break;
                        }
                    }

                    if (canBringOutNewPiece)
                    {
                        if (isComputerTurn)
                        {
                            robotOut(); // Computer auto-brings out new piece
                            yield break; // Exit after bringing out piece
                        }
                        // For human players, let them click to choose
                        yield break;
                    }
                    // If no new pieces can come out but rolled 6, continue to move existing pieces
                }

                // If no new pieces to bring out, or didn't roll 6, then move existing pieces
                if (outPlayer > 0)
                {
                    // Check how many pieces can actually move
                    int movablePieces = 0;
                    playerPice onlyMovablePiece = null;

                    for (int i = 0; i < playerPices.Count; i++)
                    {
                        if (playerPices[i].isReady && playerPices[i].isPathPointAvailableToMove(gameManager.gm.numOfStepsToMove, playerPices[i].numofStepsAllreadyMove, currentPathPoin))
                        {
                            movablePieces++;
                            onlyMovablePiece = playerPices[i];
                        }
                    }

                    if (isComputerTurn)
                    {
                        // Computer auto-moves
                        currentPlayerPice.MovePlayer(currentPathPoin);
                    }
                    else if (movablePieces == 1)
                    {
                        // Auto-move if only one piece can move
                        onlyMovablePiece.MovePlayer(currentPathPoin);
                        gameManager.gm.canPlayerMove = false;
                    }
                    // If multiple pieces can move, let human choose by clicking
                }
            }
            else
            {
                yield return new WaitForSeconds(0.5f);
                gameManager.gm.canDiceTransfer = true;
                gameManager.gm.rolingDiceTransfer();
            }

            if (generateRandomNumberDice != null)
            {
                StopCoroutine(rolingDice());
            }
        }
    }

    // ADDED: Adaptive random number generation with safety net
    private int GetAdaptiveRandomNumber(int maxnum)
    {
        // Safety net: Force 6 if too many consecutive non-6 rolls
        if (consecutiveNonSix >= SAFETY_NET_THRESHOLD && maxnum == 6)
        {
            return 5; // Index 5 = value 6
        }

        // Calculate adaptive probability for rolling 6
        if (maxnum == 6)
        {
            float currentSixChance = BASE_SIX_CHANCE + (consecutiveNonSix * CHANCE_INCREMENT);
            currentSixChance = Mathf.Min(currentSixChance, MAX_SIX_CHANCE);

            float randomValue = Random.Range(0f, 100f);

            if (randomValue <= currentSixChance)
            {
                return 5; // Index 5 = value 6
            }
            else
            {
                // Roll 1-5 with equal probability
                return Random.Range(0, 5);
            }
        }
        else
        {
            // When maxnum is 5 (due to totalSix == 2), use normal random
            return Random.Range(0, maxnum);
        }
    }

    int outPlayer;
    List<playerPice> playerPices;
    pathPoint[] currentPathPoin;
    playerPice currentPlayerPice;

    public void outPlayers()
    {
        if (gameManager.gm.rolingDice == gameManager.gm.rolingDices[0])
        {
            playerPices = gameManager.gm.bluePlayer;
            currentPathPoin = playerPices[0].paathParent.BluePath;
            outPlayer = gameManager.gm.blueOutPlayer;
        }
        else if (gameManager.gm.rolingDice == gameManager.gm.rolingDices[1])
        {
            playerPices = gameManager.gm.redPlayer;
            currentPathPoin = playerPices[0].paathParent.RedPath;
            outPlayer = gameManager.gm.redOutPlayer;
        }
        else if (gameManager.gm.rolingDice == gameManager.gm.rolingDices[2])
        {
            playerPices = gameManager.gm.greenPlayer;
            currentPathPoin = playerPices[0].paathParent.GreenPath;
            outPlayer = gameManager.gm.greenOutPlayer;
        }
        else
        {
            playerPices = gameManager.gm.yellowPlayer;
            currentPathPoin = playerPices[0].paathParent.YellowPath;
            outPlayer = gameManager.gm.yellowOutPlayer;
        }
    }

    public bool playerCanMove()
    {
        // PRIORITY 1: If rolled 6 and can bring out new pieces, that takes priority
        if (gameManager.gm.numOfStepsToMove == 6 )
        {
            for (int i = 0; i < playerPices.Count; i++)
            {
                if (!playerPices[i].isReady && !playerPices[i].isCompleted)
                {
                    return true; // Can bring out a new piece
                }
            }
        }

        // PRIORITY 2: Check if existing pieces can move
        if (outPlayer > 0)
        {
            for (int i = 0; i < playerPices.Count; i++)
            {
                if (playerPices[i].isReady && !playerPices[i].isCompleted)
                {
                    if (playerPices[i].isPathPointAvailableToMove(gameManager.gm.numOfStepsToMove, playerPices[i].numofStepsAllreadyMove, currentPathPoin))
                    {
                        currentPlayerPice = playerPices[i];
                        return true;
                    }
                }
            }
        }

        return false;
    }

    void readyToMove(int pos)
    {
        if (gameManager.gm.rolingDice == gameManager.gm.rolingDices[0])
        {
            gameManager.gm.blueOutPlayer += 1;
        }
        else if (gameManager.gm.rolingDice == gameManager.gm.rolingDices[1])
        {
            gameManager.gm.redOutPlayer += 1;
        }
        else if (gameManager.gm.rolingDice == gameManager.gm.rolingDices[2])
        {
            gameManager.gm.greenOutPlayer += 1;
        }
        else
        {
            gameManager.gm.yellowOutPlayer += 1;
        }
        playerPices[pos].MakePlayerReadyToMove(currentPathPoin);
    }

    void robotOut()
    {
        for (int i = 0; i < playerPices.Count; i++)
        {
            if (!playerPices[i].isReady && !playerPices[i].isCompleted)
            {
                readyToMove(i);
                return;
            }
        }
    }
}