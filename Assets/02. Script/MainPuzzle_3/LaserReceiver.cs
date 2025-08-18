using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserReceiver : MonoBehaviour, LaserPuzzle.ILaserInteractable
{
    public Color color;
    [SerializeField] private bool isActive = false;

    private LaserPuzzleManager manager;

    private void Start()
    {
        manager = transform.parent.GetComponent<LaserPuzzleManager>();
        manager.OnObjectChange += ResetState;
    }

    public void Activate()
    {
        isActive = true;
    }

    public void OnLaserHit(Game.Common.LaserHitInfo laserHitInfo)
    {
        Debug.Log("Hit");
        if(laserHitInfo.laserColor == color)
        {
            Activate();
        }
    }

    private void ResetState()
    {
        isActive = false;
    }

    public bool CheckActive() => isActive; 
}
