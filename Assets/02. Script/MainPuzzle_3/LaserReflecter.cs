using Game.Common;
using LaserPuzzle;
using UnityEngine;

public class LaserReflecter : MonoBehaviour, IInteractable, ILaserInteractable
{
    private LaserRaycaster raycaster;

    private void Awake()
    {
        raycaster = GetComponent<LaserRaycaster>();
    }

    public void OnClick()
    {
        // È¸Àü
    }

    public void OnLaserHit(LaserHitInfo laserHitInfo)
    {
        Debug.Log("hit");
        Vector3 reflectDir = Vector3.Reflect(laserHitInfo.incomingDirection, laserHitInfo.hitNormal);
        if(raycaster != null)
            raycaster.CastLaser(transform.position, reflectDir, laserHitInfo.laserColor, Constants.LASER_MAX_DISTANCE);
    }
}
