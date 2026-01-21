using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.RuleTile.TilingRuleOutput;

[Serializable]
public class EnemyPatrolState : State
{
    private EntityController controller;
    private Coroutine patrolCoroutine;
    private SpriteRenderer renderer;
    public override void Awake()
    {
        base.Awake();
        controller = owner.GetComponent<EntityController>();
        renderer = owner.GetComponentInChildren<SpriteRenderer>();
    }
    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        if (patrolCoroutine == null)
        {
            patrolCoroutine = controller.StartCoroutine(controller.EnemyPatrol());
            renderer.color = Color.white;
        }
    }

    public override void OnTriggerEnter2D(Collider2D collision){ }

    public override void OnTriggerExit2D(Collider2D collision){ }                                                                                                  

    public override void OnExit()
    {
        base.OnExit();
        if (patrolCoroutine != null)
        {
            controller.StopCoroutine(patrolCoroutine);
            patrolCoroutine = null;
        }

    }
}
