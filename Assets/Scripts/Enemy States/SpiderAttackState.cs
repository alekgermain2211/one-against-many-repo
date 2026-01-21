using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SpiderAttackState : State
{
    private EntityController controller;
    private Coroutine attackCoroutine;
    private CircleCollider2D circleCollider;
    private GameObject spiderClone;

    protected static readonly int ANIM_ATTACK_LEFT = Animator.StringToHash("isAttackingLeft");
    protected static readonly int ANIM_ATTACK_RIGHT = Animator.StringToHash("isAttackingRight");
    public override void Awake()
    {
        base.Awake();
        controller = owner.GetComponent<EntityController>();
        circleCollider = owner.GetComponentInChildren<CircleCollider2D>();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        attackCoroutine = owner.StartCoroutine(SlashAttack());
        circleCollider.radius = 3;
    }

    public override void OnExit()
    {
        base.OnExit();
        circleCollider.radius = 8;
        if (attackCoroutine != null)
        {
            owner.StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }


    public override void Update()
    {
        base.Update();
        controller.ChasePlayer();
    }

    private IEnumerator SlashAttack()
    {
        while (true)
        {
            int enemyDirection;
            GameObject target = GameObject.FindGameObjectWithTag("Player");

            if (target.transform.position.x < controller.transform.position.x)
            {
                enemyDirection = -1;
            }
            else
            {
                enemyDirection = 1;
            }
            if (AudioSystem.GetInstance() != null)
            {
                AudioSystem.GetInstance().PlaySound(ESound.ON_SPIDER_ATTACK, owner.transform.position);
            }
            if (enemyDirection > 0)
            {
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, true);
                yield return new WaitForSeconds(0.5f);
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, false);
            }
            else if (enemyDirection < 0)
            {
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, true);
                yield return new WaitForSeconds(0.5f);
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, false);
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
}
