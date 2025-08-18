using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LaserPuzzleManager : MonoBehaviour
{
    [SerializeField] private LaserEmitter[] emitters;
    [SerializeField] private LaserReceiver[] receivers;

    public event Action OnObjectChange;

    private void Start()
    {
        emitters = GetComponentsInChildren<LaserEmitter>();
        receivers = GetComponentsInChildren<LaserReceiver>();

        FireAllLaser();
    }

    public void RecalculateLaser()
    {
        OnObjectChange.Invoke();
        FireAllLaser();
    }

    private void FireAllLaser()
    {
        foreach (LaserEmitter emitter in emitters)
        {
            emitter.FireLaser();
        }
    }

    public void CheckCompletion()
    {
        foreach(LaserReceiver receiver in receivers)
        {
            if(!receiver.CheckActive())
            {
                //하나라도 활성화 X
                return;
            }
        }

        Debug.Log("Puzzle Clear");
        // 퍼즐 클리어
        // 클리어했다는 정보를 넘김?
    }
}
