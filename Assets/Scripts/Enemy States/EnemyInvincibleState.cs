using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.RuleTile.TilingRuleOutput;

[Serializable]
public class EnemyInvincibleState : State
{
    private EntityController controller;
    private Coroutine patrolCoroutine;
    private SpriteRenderer renderer;

    public float delay;
    private float colorTimer;
    private float stateTimer;
    public override void Awake()
    {
        base.Awake();
        controller = owner.GetComponent<EntityController>();
    }
    public override void OnEnter()
    { 
        base.OnEnter();
        renderer = owner.GetComponentInChildren<SpriteRenderer>();
        colorTimer = 0;
        stateTimer = 0;
        delay = 10;
    }

    public override void Update()
    {
        base.Update();

        stateTimer += Time.deltaTime;
        if (stateTimer >= delay)
        {
            owner.ChangeState<EnemyPatrolState>();
        }

        if (colorTimer < delay)
        {
            colorTimer += Time.deltaTime;
            float hue = Mathf.Repeat(Time.time * 0.5f, 1f);
            Color rainbowColor = Color.HSVToRGB(hue, 1f, 1f);

            renderer.color = rainbowColor;
        }

        if (patrolCoroutine == null)
        {
            patrolCoroutine = controller.StartCoroutine(controller.EnemyPatrol());
        }
    }

    public override void OnTriggerEnter2D(Collider2D collision){}

    public override void OnTriggerExit2D(Collider2D collision){}                                                                                                  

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
