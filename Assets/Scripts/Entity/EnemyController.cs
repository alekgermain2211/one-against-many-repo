using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : EntityController
{
    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player)
        {
            Collider2D playerCol = player.GetComponent<BoxCollider2D>();
            Collider2D enemyCol = GetComponent<BoxCollider2D>();

            if (playerCol && enemyCol)
            {
                Physics2D.IgnoreCollision(playerCol, enemyCol);
            }
        }
    }
}
