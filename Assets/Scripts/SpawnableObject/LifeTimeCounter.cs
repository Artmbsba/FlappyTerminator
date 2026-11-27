using System;
using System.Collections;
using UnityEngine;

public class LifeTimeCounter: MonoBehaviour
{
    public event Action TimeUped;

    public void StartCounter(float delay)
    {
        StartCoroutine(CountingTimeOfLife(delay));
    }
   
    private IEnumerator CountingTimeOfLife(float delay)
    {
        var wait = new WaitForSeconds(delay);

        yield return wait;

        TimeUped?.Invoke();
    }
}