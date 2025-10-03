using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class pathParent : playerPice
{
    
    public pathPoint[] RedPath;
    public pathPoint[] GreenPath;
    public pathPoint[] YellowPath;
    public pathPoint[] BluePath;

    public float[] scales;
    public float[] positionDifference;
    public pathPoint[] BasePoint;
    public List<pathPoint> safePoints;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
