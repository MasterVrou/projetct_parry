using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SwordState { Sheathed, Drawn }

[RequireComponent(typeof(MeterResource))]
public class SwordController : MonoBehaviour
{
    [Header("Drawn State")]
    [SerializeField] private float drainRatePerSecond = 20f; // meter drained per second while drawn

    public SwordState CurrentState { get; private set; } = SwordState.Sheathed;

    private MeterResource meter;

    public System.Action OnDrawn;
    public System.Action OnSheathed;

    private void Awake()
    {
        meter = GetComponent<MeterResource>();
    }

    private void Update()
    {
        HandleDrawInput();

        if (CurrentState == SwordState.Drawn)
        {
            meter.DrainMeter(drainRatePerSecond * Time.deltaTime);
            if (meter.IsEmpty)
            {
                Sheath();
            }
        }
    }

    private void HandleDrawInput()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (CurrentState == SwordState.Sheathed && meter.IsFull)
            {
                Draw();
            }
        }
    }

    private void Draw()
    {
        CurrentState = SwordState.Drawn;
        OnDrawn?.Invoke();
    }

    private void Sheath()
    {
        CurrentState = SwordState.Sheathed;
        OnSheathed?.Invoke();
    }
}
