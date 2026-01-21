using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private float radius;
    [SerializeField] private float damage;

    void Update()
    {
       if(Input.GetKeyDown(KeyCode.Space))
        {
            Explode();
        }
    }
    public void Explode()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent(out IExplode explodeable))
            {
                explodeable.Explode(transform.position, damage);
            }
        }
    }
}
