using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AttackState : State
{
    private EntityController controller;

    protected static readonly int ANIM_ATTACK_LEFT = Animator.StringToHash("isAttackingLeft");
    protected static readonly int ANIM_ATTACK_RIGHT = Animator.StringToHash("isAttackingRight");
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
        owner.StartCoroutine(MeleeAttack());
        controller.ChasePlayer();
    }

    private IEnumerator MeleeAttack()
    {
        if (controller.IsIdleRight())
        {
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, true);
            yield return new WaitForSeconds(0.5f);
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, false);
        }
        else if (controller.IsIdleRight() == false)
        {
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, true);
            yield return new WaitForSeconds(0.5f);
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, false);
        }
        owner.ChangeState<PlayerBasicState>();
    }
}
