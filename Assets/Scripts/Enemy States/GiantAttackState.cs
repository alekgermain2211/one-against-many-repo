using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GiantAttackState : State
{
    private EntityController controller;
    private Coroutine attackCoroutine;
    private CircleCollider2D circleCollider;
    private BoxCollider2D hitBox;
    private Vector2 defaultColSize;
    private Vector2 stompColSize;
    private bool colSizeChange;

    protected static readonly int ANIM_ATTACK_LEFT = Animator.StringToHash("isAttackingLeft");
    protected static readonly int ANIM_ATTACK_RIGHT = Animator.StringToHash("isAttackingRight");
    public override void Awake()
    {
        base.Awake();
        
        controller = owner.GetComponent<EntityController>();
        circleCollider = owner.GetComponentInChildren<CircleCollider2D>();
        defaultColSize = new Vector2(2.5f, 5.3f);
        stompColSize = new Vector2(7, 5.3f);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        attackCoroutine = owner.StartCoroutine(StompAttack());
        hitBox = owner.transform.Find("Damage Trigger").GetComponent<BoxCollider2D>();
        hitBox.size = defaultColSize;
        circleCollider.radius = 6;
    }

    public override void OnExit()
    {
        base.OnExit();
        hitBox.size = defaultColSize;
        if (circleCollider != null)
        {
            circleCollider.radius = 8;
        }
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
        if(colSizeChange)
        {
            hitBox.size = stompColSize;
        }
        else
        {
            hitBox.size = defaultColSize;
        }
    }

    private IEnumerator StompAttack()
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
                AudioSystem.GetInstance().PlaySound(ESound.ON_GIANT_ATTACK, owner.transform.position);
            }
            if (enemyDirection > 0)
            {
                colSizeChange = true;
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, true);
                yield return new WaitForSeconds(0.5f);
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_RIGHT, false);
                colSizeChange = false;
            }
            else if (enemyDirection < 0)
            {
                colSizeChange = true;
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, true);
                yield return new WaitForSeconds(0.5f);
                controller.GetComponentInChildren<Animator>().SetBool(ANIM_ATTACK_LEFT, false);
                colSizeChange = false;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
}
