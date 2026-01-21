using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

[Serializable]
public class HitState : State
{
    public EntityController controller;
    public Entity entity;
    public Coroutine hitCoroutine;
    public Rigidbody2D rigidbody;

    protected static readonly int ANIM_HIT_LEFT = Animator.StringToHash("isDamagedLeft");
    protected static readonly int ANIM_HIT_RIGHT = Animator.StringToHash("isDamagedRight");
    public override void Awake()
    {
        base.Awake();
    }
    public override void OnEnter()
    {
        base.OnEnter();
        controller = owner.GetComponent<EntityController>();
        entity = owner.GetComponent<Entity>();
        rigidbody = owner.GetComponent<Rigidbody2D>();
        hitCoroutine = owner.StartCoroutine(PlayerHitAnim(controller.LastCollider));
    }

    public override void OnExit()
    {
        base.OnExit();
        if(hitCoroutine != null)
        {
            owner.StopCoroutine(hitCoroutine);
        }
    }

    public IEnumerator PlayerHitAnim(Collider2D collision)
    {
        Vector2 hitDirection = (owner.transform.position - collision.transform.position).normalized;
        float horizontalDirection = Vector2.Dot(hitDirection, Vector2.right);
        float verticalDirection = Vector2.Dot(hitDirection, Vector2.up);
        rigidbody.velocity = Vector2.zero;

        if (verticalDirection > 0)
        {
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_HIT_LEFT, true);
            rigidbody.AddForce(Vector2.up * 0.0005f, ForceMode2D.Impulse);
        }
        else
        {
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_HIT_RIGHT, true);
            rigidbody.AddForce(Vector2.up * -1 * 0.0005f, ForceMode2D.Impulse);
        }

        if (horizontalDirection > 0)
        {
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_HIT_LEFT, true);
            rigidbody.AddForce(Vector2.right * 0.0005f, ForceMode2D.Impulse);
        }
        else
        {
            controller.GetComponentInChildren<Animator>().SetBool(ANIM_HIT_RIGHT, true);
            rigidbody.AddForce(Vector2.right * -1 * 0.0005f, ForceMode2D.Impulse);
        }
        yield return new WaitForSeconds(0.5f);

        if (entity.CurrentHealth > 0)
        {
            owner.ChangeState<PlayerBasicState>();
        }
    }
}
