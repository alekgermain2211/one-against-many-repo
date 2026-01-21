using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class EmbiggenEffect : Effect
{
    public override void Execute(params CommandArguments[] args)
    {
        Entity entity = (Entity)(args.FirstOrDefault(x => x.ID == "owner").Value);
        entity.ScaleUp();
        Debug.Log("EMBIGGEN EFFECT");
        Item item = (Item)(args.FirstOrDefault(x => x.ID == "Item").Value);
        entity.RemoveItem(item);
    }
}
