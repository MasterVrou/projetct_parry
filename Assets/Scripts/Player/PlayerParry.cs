using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeterResource))]
public class PlayerParry : MonoBehaviour
{
    [Header("Parry Settings")]
    [SerializeField] private float parryRange = 1.2f;
    [SerializeField] private float meterGainOnSuccess = 25f;
    [SerializeField] private LayerMask enemyAttackLayer;

    private MeterResource meter;
    private SwordController swordController;

    private void Awake()
    {
        meter = GetComponent<MeterResource>();
        swordController = GetComponent<SwordController>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1)) // Right mouse button
        {
            TryParry();
        }
    }

    private void TryParry()
    {
        // Only allow parrying while sheathed (tune later if you want it to also work while drawn)
        if (swordController != null && swordController.CurrentState != SwordState.Sheathed)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, parryRange, enemyAttackLayer);

        bool parriedSomething = false;

        foreach (var hit in hits)
        {
            EnemyAttackTest attack = hit.GetComponent<EnemyAttackTest>();
            if (attack != null && attack.IsParryable)
            {
                attack.OnParried();
                meter.AddMeter(meterGainOnSuccess);
                parriedSomething = true;
            }
        }

        if (parriedSomething)
        {
            Debug.Log("Parry success! Meter: " + meter.Current);
        }
        else
        {
            Debug.Log("Parry whiffed.");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, parryRange);
    }
}
