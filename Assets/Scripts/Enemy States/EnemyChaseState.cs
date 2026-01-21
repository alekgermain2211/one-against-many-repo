using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.RuleTile.TilingRuleOutput;

[Serializable]
public class EnemyChaseState : State
{
    private EntityController controller;
    private float timer = 0;
    private float delay = 5;
    public override void Awake()
    {
        base.Awake();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        controller = owner.GetComponent<EntityController>();
    }

    public override void Update()
    {
        base.Update();
        controller.ChasePlayer();
        ChangeStateToAttack();
        timer += Time.deltaTime;
        if (owner.gameObject.tag == "Spider" && timer > delay)
        {
            controller.SpiderClones();
            timer = 0;
        }
    }


    private void ChangeStateToAttack()
    {
        GameObject target = GameObject.FindGameObjectWithTag("Player");
        float distance = Vector3.Distance(target.transform.position, controller.transform.position);

        if(owner.gameObject.tag == "Spider" && distance <= 1.5f)
        {
            owner.ChangeState<SpiderAttackState>();
        }
        if (owner.gameObject.tag == "Slayer" && distance <= 6)
        {
            owner.ChangeState<SlayerAttackState>();
        }
        if (owner.gameObject.tag == "Mushroom" && distance <= 2)
        {
            owner.ChangeState<MushroomAttackState>();
        }
        if (owner.gameObject.tag == "Giant" && distance <= 6)
        {
            owner.ChangeState<GiantAttackState>();
        }
    }
}

