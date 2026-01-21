using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[Serializable]
public class HealEffect : Effect
{
    [SerializeField] private int healAmount;

    public override void Execute(params CommandArguments[] args)
    {
        Entity entity = (Entity)(args.FirstOrDefault(x => x.ID == "owner").Value);
        entity.Heal(healAmount);
        Item item = (Item)(args.FirstOrDefault(x => x.ID == "Item").Value);
        entity.RemoveItem(item);
    }
}
                  