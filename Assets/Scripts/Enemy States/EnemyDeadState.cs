using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyDeadState : State
{
    private EntityController controller;
    private Coroutine deathCoroutine;

    public override void Awake()
    {
        base.Awake();
    }
    public override void OnEnter()
    {
        base.OnEnter();
        controller = owner.GetComponent<EntityController>();
        deathCoroutine = controller.StartCoroutine(DeadCoroutine());

        if (AudioSystem.GetInstance() != null)
        {
            if (controller.gameObject.tag == "Spider")
            {
                AudioSystem.GetInstance().PlaySound(ESound.ON_SPIDER_DEATH, owner.transform.position);
            }
            if (controller.gameObject.tag == "Slayer")
            {
                AudioSystem.GetInstance().PlaySound(ESound.ON_SLAYER_DEATH, owner.transform.position);
            }
            if (controller.gameObject.tag == "Mushroom")
            {
                AudioSystem.GetInstance().PlaySound(ESound.ON_MUSH_DEATH, owner.transform.position);
            }
            if (controller.gameObject.tag == "Giant")
            {
                AudioSystem.GetInstance().PlaySound(ESound.ON_GIANT_DEATH, owner.transform.position);
            }
        }
    }

    public IEnumerator DeadCoroutine()
    {
        controller.GetComponentInChildren<CircleCollider2D>().enabled = false;
        controller.EnemyDeathAnim();
        yield return new WaitForSeconds(2.5f);
        controller.OnDestroy();
    }
}
