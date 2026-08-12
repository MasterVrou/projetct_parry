using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AttackState { Idle, Telegraph, Active, Recovery }

// Simple test enemy attack for trying out the parry system.
// Loops automatically: Idle -> Telegraph -> Active -> Recovery -> Idle
public class EnemyAttackTest : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float telegraphDuration = 0.6f;
    [SerializeField] private float activeDuration = 0.2f;
    [SerializeField] private float recoveryDuration = 0.8f;
    [SerializeField] private float idleDuration = 1f;

    [Header("Parry")]
    [SerializeField] private bool isParryable = true;

    public AttackState CurrentState { get; private set; } = AttackState.Idle;
    public bool IsParryable => isParryable && CurrentState == AttackState.Telegraph;

    private float stateTimer;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        stateTimer += Time.deltaTime;

        switch (CurrentState)
        {
            case AttackState.Idle:
                if (stateTimer >= idleDuration) ChangeState(AttackState.Telegraph);
                break;
            case AttackState.Telegraph:
                if (stateTimer >= telegraphDuration) ChangeState(AttackState.Active);
                break;
            case AttackState.Active:
                if (stateTimer >= activeDuration) ChangeState(AttackState.Recovery);
                break;
            case AttackState.Recovery:
                if (stateTimer >= recoveryDuration) ChangeState(AttackState.Idle);
                break;
        }
    }

    private void ChangeState(AttackState newState)
    {
        CurrentState = newState;
        stateTimer = 0f;
        UpdateColor();
    }

    // Called by PlayerParry when this attack gets successfully parried
    public void OnParried()
    {
        if (!IsParryable) return;
        ChangeState(AttackState.Recovery); // interrupt attack, send straight to recovery
    }

    private void UpdateColor()
    {
        if (sr == null) return;
        switch (CurrentState)
        {
            case AttackState.Idle: sr.color = Color.white; break;
            case AttackState.Telegraph: sr.color = Color.yellow; break; // parry window
            case AttackState.Active: sr.color = Color.red; break;       // deals damage
            case AttackState.Recovery: sr.color = Color.gray; break;
        }
    }
}
