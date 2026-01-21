using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyHitState : State
{
    public EntityController controller;
    public Coroutine hitCoroutine;

    public override void Awake()
    {
        base.Awake();
    }
    public override void OnEnter()
    {  
        base.OnEnter();
        controller = owner.GetComponent<EntityController>();
        hitCoroutine = owner.StartCoroutine(ChangeStateTimer());
        controller.EnemyHitAnim();
    }

    public override void OnExit()
    {
        base.OnExit();
        owner.StopCoroutine(hitCoroutine);
    }

    private IEnumerator ChangeStateTimer()
    {
        yield return new WaitForSeconds(0.5f);
        owner.ChangeState<EnemyPatrolState>();
    }
}
