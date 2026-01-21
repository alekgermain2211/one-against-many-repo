using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DeadState : State
{
    private EntityController controller;
    private Coroutine deathCoroutine;
    private Rigidbody2D rigidbody;

    public override void Awake()
    {
        base.Awake();
    }
    public override void OnEnter()
    {
        base.OnEnter();
        controller = owner.GetComponent<EntityController>();
        rigidbody = owner.GetComponent<Rigidbody2D>();
        rigidbody.velocity = Vector2.zero;
        deathCoroutine = controller.StartCoroutine(DeadCoroutine());
    }
    public IEnumerator DeadCoroutine()
    {
        controller.PlayerDeathAnim();
        yield return new WaitForSeconds(2.5f);
        controller.OnDestroy();
    }
}
