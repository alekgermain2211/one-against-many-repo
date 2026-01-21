using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderTriggers : EntityController
{
    private bool isHit;

    private void Awake()
    {
        stateMachine = GetComponentInParent<StateMachine>();
        entity = GetComponentInParent<Entity>();
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        isHit = false;
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag("Player"))
        {
            if(gameObject.CompareTag("ChaseTrigger"))
            {
                stateMachine.ChangeState<EnemyChaseState>();
            }
            if (gameObject.CompareTag("DamageTrigger"))
            {
                Entity player = collision.GetComponent<Entity>();
                EntityController controller = collision.GetComponent<EntityController>();
                if (controller != null && !controller.playerIsInvincible)
                {
                    if(!isHit)
                    {
                        player.TakeDamage(entity.Data.attack);
                        isHit = true;
                    }
                }
            }
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag("Player"))
        {
            if (gameObject.CompareTag("ChaseTrigger"))
            {
                stateMachine.ChangeState<EnemyPatrolState>();
            }
        }
    }
}
