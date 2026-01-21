using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

[Serializable]
public class SlayerAttackState : State
{
    private EntityController controller;
    private Coroutine projectileCoroutine;

    protected static readonly int ANIM_ATTACK_LEFT = Animator.StringToHash("isAttackingLeft");
    protected static readonly int ANIM_ATTACK_RIGHT = Animator.StringToHash("isAttackingRight");
    public override void Awake()
    {
        base.Awake();

        controller = owner.GetComponent<EntityController>();
    }
    public override void OnEnter()
    {
        base.OnEnter();
        projectileCoroutine = owner.StartCoroutine(SlayerProjectileAttack());
        if (AudioSystem.GetInstance() != null)
        {
            AudioSystem.GetInstance().PlaySound(ESound.ON_SLAYER_ATTACK, owner.transform.position);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        if (projectileCoroutine != null)
        {
            owner.StopCoroutine(projectileCoroutine);
            projectileCoroutine = null;
        }
    }

    private IEnumerator SlayerProjectileAttack()
    {
        while (true)
        {
            int enemyDirection;
            GameObject target = GameObject.FindGameObjectWithTag("Player");
            Vector3 slayerPosition = owner.transform.position;
            Vector3 slayerAim = target.transform.position - slayerPosition;

            if (target.transform.position.x < controller.transform.position.x)
            {
                enemyDirection = -1;
            }
            else
            {
                enemyDirection = 1;
            }

            if (enemyDirection > 0)
            {
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, true);
                yield return new WaitForSeconds(0.66f);
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, false);
            }
            else if (enemyDirection < 0)
            {
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, true);
                yield return new WaitForSeconds(0.66f);
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, false);
            }

            controller.StartProjectileAttack(slayerAim);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
