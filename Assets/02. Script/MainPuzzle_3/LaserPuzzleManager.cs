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
        FireAllLaser();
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
        //StartCoroutine(wait1f());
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
            }
        }
    }

    IEnumerator wait1f()
    {
        yield return new WaitForSeconds(0.05f);
        FireAllLaser();
    }
}
