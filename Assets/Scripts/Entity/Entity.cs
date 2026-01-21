using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Entity : MonoBehaviour, IExplode
{
    public event OnDead OnDeath;
    public event OnDamage OnDamage;
    public event OnHeal OnHeal;

    [SerializeField] private EntityData data;
    public StateMachine stateMachine;
    private float currentHealth;
    private bool isInvincible = false;
    private bool isDead = false;
    public bool IsPlayer;
    private WaveManager waveManager;
    private ItemUIManager itemUIManager;
    public EntityData Data => data;
    public float CurrentHealth => currentHealth;
    private float shieldPoints;

    [Header("Inventory")]
    [SerializeField] private List<Item> inventory;

    public List<Item> Inventory => inventory;

    public void AddItem(Item item)
    {
        inventory.Add(item);
    }

    public void RemoveItem(Item item)
    {
        inventory.Remove(item);
    }

    public void ClearItems()
    {
        inventory.Clear();
    }

    public void TriggerEffect(EEffectType type, params CommandArguments[] args)
    {
        List<CommandArguments> newArgs = new List<CommandArguments>();
        newArgs.AddRange(args);
        newArgs.Add(new CommandArguments { Value = this, ID = "owner" });

        inventory.ToList().ForEach(item =>
        {
            List<CommandArguments> newArgs2 = new List<CommandArguments>();
            newArgs2.AddRange(newArgs);
            newArgs2.Add(new CommandArguments { ID = "Item", Value = item });

            item.Execute(type, newArgs2.ToArray());
        });
    }

    private void Awake()
    {
        waveManager = GetComponent<WaveManager>();
        data.ResetScriptableValues();
        currentHealth = data.maxHealth;
        isDead = false;
    }

    private void Start()
    {
        itemUIManager = GameObject.FindObjectOfType<ItemUIManager>();
    }

    public void OnEnable()
    {
        GameManager.Instance.OnSave += Save;
        GameManager.Instance.OnLoad += Load;
    }

    public void OnDisable()
    {
        GameManager.Instance.OnSave -= Save;
        GameManager.Instance.OnLoad -= Load;
    }

    private void Save(GameSave save)
    {
        if (IsPlayer)
        {
            save.currentHealth = currentHealth;
            save.playerPos = transform.position;
        }
    }

    private void Load(GameSave save)
    {
        if (IsPlayer)
        {
            currentHealth = save.currentHealth;
            OnDamage?.Invoke(currentHealth);
            transform.position = save.playerPos;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, data.maxHealth);
        OnDamage?.Invoke(currentHealth);

        if (currentHealth <= 10)
        {
            TriggerEffect(EEffectType.ON_CRITICAL_HEALTH);
            itemUIManager.healItemUI.SetActive(false);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, data.maxHealth);

        OnHeal?.Invoke(amount);
    }

    public void SpeedBoost(float amount)
    {
        data.speed += amount;
        data.force += amount;
        StartCoroutine(SpeedBoosterTimer(10f));
    }

    private IEnumerator SpeedBoosterTimer(float amount)
    {
        yield return new WaitForSeconds(amount);
        data.speed -= amount;
        data.force -= amount;
        itemUIManager.speedItemUI.SetActive(false);
    }

    public void DamageBoost(float amount)
    {
        data.attack += amount;
        StartCoroutine(DamageBoosterTimer(amount));
    }

    private IEnumerator DamageBoosterTimer(float amount)
    {
        yield return new WaitForSeconds(10f);
        data.attack -= amount;
        itemUIManager.damageItemUI.SetActive(false);
    }

    public void ChangeStateToInvincibility()
    {
        stateMachine.ChangeState<InvincibleState>();
    }

    public void ScaleUp()
    {
        StartCoroutine(ScaleDownTimer(10f));
        gameObject.transform.localScale = new Vector3(2, 2, 2);
    }

    private IEnumerator ScaleDownTimer(float amount)
    {
        yield return new WaitForSeconds(amount);
        gameObject.transform.localScale = Vector3.one;
        itemUIManager.embiggenItemUI.SetActive(false);
    }

    public void Die()
    {
        isDead = true;

        OnDeath?.Invoke();
    }

    public void Explode(Vector2 position, float damage)
    {
        TakeDamage(damage);
    }

    public IEnumerator EnemyPatrol()
    {
        yield return new WaitForSeconds(1.5f);
    }


}
