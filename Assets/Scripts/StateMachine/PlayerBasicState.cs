using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

[Serializable]
public class PlayerBasicState : State
{
    private EntityController controller;
    private SpriteRenderer renderer;
    private readonly string HORIZONTAL_INPUT = "Horizontal";
    private readonly string VERTICAL_INPUT = "Vertical";

    public override void Awake()
    {
        base.Awake();
    }
    public override void OnEnter()
    {
        renderer = owner.GetComponentInChildren<SpriteRenderer>();
        renderer.color = Color.white;
        base.OnEnter();
        controller = owner.GetComponent<EntityController>();
    }
    public override void OnExit()
    {
        base.OnExit();
    }
    public override void Update()
    {
        PlayerMovement();
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 playerPosition = owner.transform.position;
            Vector2 playerAim = (Vector2)(Camera.main.ScreenToWorldPoint(Input.mousePosition)) - playerPosition;
            controller.StartProjectileAttack(playerAim);
            if(AudioSystem.GetInstance() != null)
            {
                AudioSystem.GetInstance().PlaySound(ESound.PROJECTILE_ATTACK, owner.transform.position);
            }
        }
    }
    private void PlayerMovement()
    {
        float horizontalInput = Input.GetAxisRaw(HORIZONTAL_INPUT);
        float verticalInput = Input.GetAxisRaw(VERTICAL_INPUT);
        renderer.color = Color.white;
        Vector3 movement = new Vector3(horizontalInput, verticalInput, 0).normalized;
        controller.Move(movement);
    }
}
