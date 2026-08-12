using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeterResource : MonoBehaviour
{
    [Header("Meter Settings")]
    [SerializeField] private float maxMeter = 100f;
    [SerializeField] private float currentMeter = 0f;

    public float Current => currentMeter;
    public float Max => maxMeter;
    public bool IsFull => currentMeter >= maxMeter;
    public bool IsEmpty => currentMeter <= 0f;

    public void AddMeter(float amount)
    {
        currentMeter = Mathf.Clamp(currentMeter + amount, 0f, maxMeter);
    }

    public void DrainMeter(float amount)
    {
        currentMeter = Mathf.Clamp(currentMeter - amount, 0f, maxMeter);
    }

    public void SetEmpty()
    {
        currentMeter = 0f;
    }
}

