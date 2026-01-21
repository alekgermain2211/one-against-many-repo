using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private EntityController controller;
    private float playerAttack;
    private float enemyAttack;
    public bool isProjectileBig;

    private void Awake()
    {
        controller = GetComponent<EntityController>();

        PlayerController playerCharacter = FindObjectOfType<PlayerController>();
        if (playerCharacter != null)
        {
            Entity playerEntity = playerCharacter.GetComponent<Entity>();
            playerAttack = playerEntity.Data.attack;
        }

        EnemyController enemyCharacter = FindObjectOfType<EnemyController>();
        if (enemyCharacter != null)
        {
            Entity enemyEntity = enemyCharacter.GetComponent<Entity>();
            enemyAttack = enemyEntity.Data.attack;
        } 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EntityController targetController = collision.GetComponent<EntityController>();
        PlayerController playerController = collision.GetComponent<PlayerController>();

        if (collision.gameObject.layer == 6 && gameObject.tag == "Hammer")
        {
            Entity enemy = collision.GetComponent<Entity>();
            if (targetController != null && !targetController.enemyIsInvincible && enemy != null)
            {
                enemy?.TakeDamage(playerAttack);
            }
            if (!isProjectileBig)
            {
                gameObject.SetActive(false);
            }
            else
            {
                StartCoroutine(InactiveDelay());
            }
        }
        if (collision.gameObject.layer == 3 && gameObject.tag != "Hammer")
        {
            Entity player = collision.GetComponent<Entity>();
            if(playerController != null && !playerController.playerIsInvincible && player != null)
            {
                player?.TakeDamage(enemyAttack);
            }
            if (!isProjectileBig)
            {
                gameObject.SetActive(false);
            }
            else
            {
                StartCoroutine(InactiveDelay());
            }
        }
        if (collision.gameObject.layer == 7)
        {
            gameObject.SetActive(false);
        }
    }

    private IEnumerator InactiveDelay()
    {
        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
    }
}