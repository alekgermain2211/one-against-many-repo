using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class DamageBoostEffect : Effect
{
    [SerializeField] private int damageAmount;
    public override void Execute(params CommandArguments[] args)
    {
        Entity entity = (Entity)(args.FirstOrDefault(x => x.ID == "owner").Value);
        entity.DamageBoost(damageAmount);
        Item item = (Item)(args.FirstOrDefault(x => x.ID == "Item").Value);
        entity.StartCoroutine(TimerBeforeRemovingItem());
        entity.RemoveItem(item);
    }
    private IEnumerator TimerBeforeRemovingItem()
    {
        yield return new WaitForSeconds(1f);
    }
}
