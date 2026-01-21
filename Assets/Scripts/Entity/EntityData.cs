using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class EntityData : SerializedScriptableObject
{
    [SerializeField] private float defaultMaxHealth;
    [SerializeField] private float defaultSpeed;
    [SerializeField] private float defaultAttack;
    [SerializeField] private float defaultForce;

    public string spriteName;
    public float maxHealth;
    public float speed;
    public float attack;
    public float force;
    public float minPatrolTime;
    public float maxPatrolTime;
    public float minWaitTime;
    public float maxWaitTime;

    public void ResetScriptableValues()
    {
        maxHealth = defaultMaxHealth;
        speed = defaultSpeed;
        attack = defaultAttack;
        force = defaultForce;
    }
}
