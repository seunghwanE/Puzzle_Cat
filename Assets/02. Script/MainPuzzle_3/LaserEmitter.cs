using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LaserEmitter : MonoBehaviour
{
    public float maxDistance = Game.Common.Constants.LASER_MAX_DISTANCE;
    public LineRenderer lineRenderer;
    public Transform laserStartPoint;
    public Color laserColor = Color.red;

    private void Update()
    {
        FireLaser(laserStartPoint.position, laserStartPoint.forward);
    }

    private void FireLaser(Vector3 startPos, Vector3 dir)
    {
        Vector3 currentPos = startPos;
        Vector3 currentDir = dir;
        lineRenderer.positionCount = 1;
        lineRenderer.SetPosition(0, currentPos);

        if (Physics.Raycast(currentPos, currentDir, out RaycastHit hit, maxDistance))
        {
            lineRenderer.positionCount++;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, hit.point);
            lineRenderer.startColor = laserColor;
            lineRenderer.endColor = laserColor;

            
        }
        else
        {
            lineRenderer.positionCount++;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, currentPos + currentDir * maxDistance);
        }
    }
}
