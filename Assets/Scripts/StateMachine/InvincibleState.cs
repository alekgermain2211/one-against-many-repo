using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InvincibleState : State
{
    private EntityController controller;
    private Rigidbody2D rigidbody;
    private SpriteRenderer renderer;

    public float delay;
    private float colorTimer;
    private float stateTimer;

    private readonly string HORIZONTAL_INPUT = "Horizontal";
    private readonly string VERTICAL_INPUT = "Vertical";

    private ItemUIManager itemUIManager;

    public override void Awake()
    {
        base.Awake();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        colorTimer = 0;
        stateTimer = 0;
        delay = 10;
        controller = owner.GetComponent<EntityController>();
        rigidbody = owner.GetComponent<Rigidbody2D>();
        renderer = owner.GetComponentInChildren<SpriteRenderer>();
        itemUIManager = GameObject.FindObjectOfType<ItemUIManager>();
        itemUIManager.invincibilityItemUI.SetActive(true);
    }

    public override void OnExit()
    {
        base.OnExit();
        itemUIManager.invincibilityItemUI.SetActive(false);
    }

    public override void Update()
    {
        base.Update();

        stateTimer += Time.deltaTime;
        if (stateTimer >= delay)
        {
            controller.LostInvicibility();
            owner.ChangeState<PlayerBasicState>();

        }

        if (colorTimer < delay)
        {
            colorTimer += Time.deltaTime;
            float hue = Mathf.Repeat(Time.time * 0.5f, 1f);
            Color rainbowColor = Color.HSVToRGB(hue, 1f, 1f);

            renderer.color = rainbowColor;
        }

        PlayerMovement();

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 playerPosition = owner.transform.position;
            Vector2 playerAim = (Vector2)(Camera.main.ScreenToWorldPoint(Input.mousePosition)) - playerPosition;
            controller.StartProjectileAttack(playerAim);
            if (AudioSystem.GetInstance() != null)
            {
                AudioSystem.GetInstance().PlaySound(ESound.PROJECTILE_ATTACK, owner.transform.position);
            }
        }
    }

    private void PlayerMovement()
    {
        float horizontalInput = Input.GetAxisRaw(HORIZONTAL_INPUT);
        float verticalInput = Input.GetAxisRaw(VERTICAL_INPUT);

        Vector3 movement = new Vector3(horizontalInput, verticalInput, 0).normalized;
        controller.Move(movement);
    }
}
