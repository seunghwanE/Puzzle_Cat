using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LaserPuzzleManager : MonoBehaviour
{
    [SerializeField] private LaserEmitter[] emitters;
    [SerializeField] private LaserReceiver[] receivers;
    [SerializeField] private LaserRaycaster[] raycasters;

    public event Action OnObjectChange;

    private void Start()
    {
        foreach (LaserEmitter emitter in emitters)
        {
            emitter.FireLaser();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RecalculateLaser();
        }
    }

    public void RecalculateLaser()
    {
        OnObjectChange.Invoke();
    }

    public void CheckCompletion()
    {

    }
}
