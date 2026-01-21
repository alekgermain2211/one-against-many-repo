using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class SpeedBoostEffect : Effect
{
    [SerializeField] private int speedAmount;
    public override void Execute(params CommandArguments[] args)
    {
        Entity entity = (Entity)(args.FirstOrDefault(x => x.ID == "owner").Value);
        entity.SpeedBoost(speedAmount);
        Item item = (Item)(args.FirstOrDefault(x => x.ID == "Item").Value);
        entity.RemoveItem(item);
    }
}
                                                                        