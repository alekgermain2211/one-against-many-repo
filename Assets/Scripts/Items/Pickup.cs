using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] Item item;
    private float timer;
    [SerializeField] private float delay;
    [SerializeField] private float speed;
    private ItemUIManager itemUIManager;
    private Entity colEntity;

    private void Start()
    {
        itemUIManager = GameObject.FindObjectOfType<ItemUIManager>();


    }
    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= delay)
        {
            speed *= -1;
            timer = 0;
        }
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        colEntity = collision.GetComponent<Entity>();

        if (AudioSystem.GetInstance() != null)
        {
            AudioSystem.GetInstance().PlaySound(ESound.ON_ITEM_PICKUP, transform.position);
        }

        if (gameObject.tag == "HealItem")
        {
            itemUIManager.healItemUI.SetActive(true);
        }
        if (gameObject.tag == "InvicibilityItem")
        {
            itemUIManager.invincibilityItemUI.SetActive(true);
        }
        if (gameObject.tag == "SpeedItem")
        {
            itemUIManager.speedItemUI.SetActive(true);
        }
        if (gameObject.tag == "DamageItem")
        {
            itemUIManager.damageItemUI.SetActive(true);
        }
        if (gameObject.tag == "EmbiggenItem")
        {
            itemUIManager.embiggenItemUI.SetActive(true);
        }

        if (collision.gameObject.tag == "Player" || collision.gameObject.layer == 6)
        {
            if (collision.gameObject != null && colEntity != null)
            {
                colEntity.AddItem(item);
            }
            Destroy(gameObject);
        }
    }
}
