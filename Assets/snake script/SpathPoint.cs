using System.Collections.Generic;
using UnityEngine;

public class SpathPoint : MonoBehaviour
{
    public PathObjectParent pathObjectParent;
    public List<PlayerPice> playerPices = new List<PlayerPice>();
   
    void Start()
    {
        pathObjectParent = GetComponentInParent<PathObjectParent>();
    }
    
    public void AddPlayerPices(PlayerPice pathPoint)
    {
        playerPices.Add(pathPoint);
        RescalingRepositioning();
    }
    
    public void RemovePlayerPices(PlayerPice pathPoint)
    {
        if (playerPices.Contains(pathPoint))
        {
            playerPices.Remove(pathPoint);
            RescalingRepositioning();
        }
    }

    public void RescalingRepositioning()
    {
        int placCount = playerPices.Count;

        if (placCount == 0) return; // Nothing to rescale or reposition

        float scale = pathObjectParent.scales[placCount - 1];
        float offset = pathObjectParent.positionDiffer[placCount - 1] * 2.2f;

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

            playerPices[i].transform.localScale = new Vector3(scale, scale, 1f);
            playerPices[i].transform.position = transform.position + offsetPos;
            playerPices[i].GetComponentInChildren<SpriteRenderer>().sortingOrder = SpriteLayer++;
        }
    }
}
