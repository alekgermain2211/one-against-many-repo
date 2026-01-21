using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

[CreateAssetMenu, Serializable]
public class Item : SerializedScriptableObject
{
    public string name;
    public Sprite icon;

    [SerializeReference, SubclassSelector] public List<Effect> effects;

    public void Execute(EEffectType type, params CommandArguments[] args)
    {
        effects.ForEach(effect =>
        {
            if (effect.type == type)
            {
                effect.Execute(args);
            }
        });
    }
}

[Serializable]
public enum EEffectType
{
     ON_CRITICAL_HEALTH,
     ON_DAMAGE_BOOST,
     ON_SPEED_BOOST,
     ON_INVINCIBILITY,
     ON_SCALE_UP
}

[Serializable]
public abstract class Effect : ICommand
{
    public EEffectType type;
    public abstract void Execute(params CommandArguments[] args);
}
