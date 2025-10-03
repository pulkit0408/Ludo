using System.Collections;
using UnityEngine;

public class playerPice : MonoBehaviour
{
    public bool isReady;
    public bool isCompleted;
    public int numofStepsAllreadyMove;
    public int numofStepsToMove;


    public pathParent paathParent;
    Coroutine playerMovement;

    public pathPoint previousPathpoint;
    public pathPoint currentPathpoint;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [System.Obsolete]
    private void Awake()
    {
        paathParent = FindObjectOfType<pathParent>();
    }
    public void MakePlayerReadyToMove(pathPoint[] paaathParent_)
    {
        // Audio: Play piece from start sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceFromStart();
        }
        isReady = true;
        // Start smooth movement from home to first path point
        Vector3 targetPosition = paaathParent_[0].transform.position;
        StartCoroutine(SmoothMoveToPosition(targetPosition, () => {
            // Called when movement is complete
            numofStepsAllreadyMove = 1;
            gameManager.gm.numOfStepsToMove = 0;

            previousPathpoint = paaathParent_[0];
            currentPathpoint = paaathParent_[0];
            currentPathpoint.AddPlayerPice(this);

            gameManager.gm.AddPathPoint(currentPathpoint);

            gameManager.gm.rolingDiceTransfer();
        }));
    }
    public void MovePlayer(pathPoint[] paaathParent_)
    {
        playerMovement = StartCoroutine(MoveSteps(paaathParent_));
    }
    IEnumerator MoveSteps(pathPoint[] paaathParent_)
    {
        yield return new WaitForSeconds(0.2f);
        numofStepsToMove = gameManager.gm.numOfStepsToMove;
        
        for (int i = numofStepsAllreadyMove; i < (numofStepsAllreadyMove + numofStepsToMove); i++)
        {
            if (isPathPointAvailableToMove(numofStepsToMove, numofStepsAllreadyMove, paaathParent_))
            {
                // Audio: Play movement sound for each step
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayPlayerMovement();
                }
                yield return StartCoroutine(SmoothMoveToPosition(paaathParent_[i].transform.position));
            }

        }
        if (isPathPointAvailableToMove(numofStepsToMove, numofStepsAllreadyMove, paaathParent_))
        {
            numofStepsAllreadyMove += numofStepsToMove;


            gameManager.gm.RemovePathPoint(previousPathpoint);
            previousPathpoint.RemovePlayerPice(this);
            currentPathpoint = paaathParent_[numofStepsAllreadyMove - 1];
            gameManager.gm.AddPathPoint(currentPathpoint);
            bool transfer = currentPathpoint.AddPlayerPice(this);
            currentPathpoint.RescaleAndRepositionAllPlayerpice();
            previousPathpoint = currentPathpoint;
            if (gameManager.gm.numOfStepsToMove != 6 && transfer)
            {
                gameManager.gm.canDiceTransfer = true;
            }
            gameManager.gm.numOfStepsToMove = 0;
        }

        gameManager.gm.canPlayerMove = true;
        gameManager.gm.rolingDiceTransfer();

        if (playerMovement != null)
        {
            StopCoroutine("MoveSteps");
        }
    }
    IEnumerator SmoothMoveToPosition(Vector3 targetPosition, System.Action onComplete = null)
    {
        Vector3 startPosition = transform.position;
        float distance = Vector3.Distance(startPosition, targetPosition);
        float duration = distance / moveSpeed;

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float normalizedTime = elapsedTime / duration;
            float curveValue = moveCurve.Evaluate(normalizedTime);

            transform.position = Vector3.Lerp(startPosition, targetPosition, curveValue);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final position is exact
        transform.position = targetPosition;

        // Call completion callback if provided
        onComplete?.Invoke();
    }
    public bool isPathPointAvailableToMove(int numofStepsToMove, int numofStepsAllreadyMove, pathPoint[] paaathParent_)
    {
        if (numofStepsToMove == 0)
        {
            return false;
        }
        int leftNumOfpath = paaathParent_.Length - numofStepsAllreadyMove;
        if (leftNumOfpath >= numofStepsToMove)
        {
            return true;
        }

        else
        {
            return false;
        }
    }
    public void SetCompleted()
    {
        isCompleted = true;
        isReady = false; // No longer ready to move since it's completed
    }

}

