using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class EntityController : MonoBehaviour
{
    protected static readonly int ANIM_WALK_LEFT = Animator.StringToHash("isWalkingLeft");
    protected static readonly int ANIM_WALK_RIGHT = Animator.StringToHash("isWalkingRight");
    protected static readonly int ANIM_IDLE = Animator.StringToHash("isIdleRight");
    protected static readonly int ANIM_HAMMER_LEFT = Animator.StringToHash("isHammerLeft");
    protected static readonly int ANIM_HAMMER_RIGHT = Animator.StringToHash("isHammerRight");
    protected static readonly int ANIM_ATTACK_LEFT = Animator.StringToHash("isAttackingLeft");
    protected static readonly int ANIM_ATTACK_RIGHT = Animator.StringToHash("isAttackingRight");
    protected static readonly int ANIM_HIT_LEFT = Animator.StringToHash("isDamagedLeft");
    protected static readonly int ANIM_HIT_RIGHT = Animator.StringToHash("isDamagedRight");
    protected static readonly int ANIM_DEATH = Animator.StringToHash("isDead");

    [SerializeField] protected Entity entity;
    [SerializeField] protected Rigidbody2D rigidBody;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected StateMachine stateMachine;
    [SerializeField] protected Animator anim;
    [SerializeField] protected BulletPool bulletPool;
    [SerializeField] private float chaseSpeed;
    [SerializeField] private GameObject spiderPrefab;
    private GameObject spiderClone;
    private Vector2 movementDirection;
    private BoxCollider2D spriteCollider;
    private float playerHealth;
    private bool isHit = false;
    private bool isIdleRight = true;
    private bool nextDirection = true;
    private bool isEnemyDeathAnimPlayed = false;
    private bool isPlayerDeathAnimPlayed = false;
    public bool playerIsInvincible;
    public bool enemyIsInvincible;
    private Coroutine projectileCoroutine;
    private Coroutine invincibilityRoutine;
    bool walkSoundCooldown = false;
    private SpriteRenderer enemyRenderer;
    private bool projectileIsBig;
    private WaveManager waveManager;


    public float Damage => entity.Data.attack;
    public float MaxHealth => entity.Data.maxHealth;
    public float Speed => entity.Data.speed;
    public Collider2D LastCollider { get; private set; }


    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        spriteCollider = GetComponent<BoxCollider2D>();
        entity = GetComponent<Entity>();
        entity.OnDeath += OnDead;
        enemyRenderer = GetComponentInChildren<SpriteRenderer>();
        waveManager = GetComponent<WaveManager>();

        if (rigidBody == null)
        {
            rigidBody = GetComponent<Rigidbody2D>();
        }
        if (stateMachine == null)
        {
            stateMachine = GetComponent<StateMachine>();
        }
    }

    public void Update()
    {
        if (enemyIsInvincible)
        {
            SpriteColorLerp();
        }
    }

    public bool IsIdleRight()
    {
        return isIdleRight;
    }

    public void OnDead()
    {
        if (!entity.IsPlayer && entity.CurrentHealth <= 0)
        {
            stateMachine.ChangeState<EnemyDeadState>();
        }
        if (entity.IsPlayer && entity.CurrentHealth <= 0)
        {
            stateMachine.ChangeState<DeadState>();
        }
    }

    private void SpriteColorLerp()
    {
        if (enemyRenderer != null)
        {
            float hue = Mathf.Repeat(Time.time * 0.5f, 1f);
            Color rainbowColor = Color.HSVToRGB(hue, 1f, 1f);
            enemyRenderer.color = rainbowColor;
        }
    }

    public void Idle()
    {
        movementDirection = Vector2.zero;
        if (rigidBody)
        {
            rigidBody.velocity = Vector3.zero;
        }
    }

    public void Move(Vector2 movement)
    {
        anim.SetBool(ANIM_HIT_LEFT, false);
        anim.SetBool(ANIM_HIT_RIGHT, false);
        rigidBody.MovePosition(rigidBody.position + movement * entity.Data.speed * Time.fixedDeltaTime);

        if (Input.GetKey(KeyCode.D))
        {
            isIdleRight = true;
            anim.SetBool(ANIM_WALK_RIGHT, true);
            anim.SetBool(ANIM_WALK_LEFT, false);
        }
        if (Input.GetKey(KeyCode.A))
        {
            isIdleRight = false;
            anim.SetBool(ANIM_WALK_LEFT, true);
            anim.SetBool(ANIM_WALK_RIGHT, false);
        }
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
        {
            if (isIdleRight)
            {
                anim.SetBool(ANIM_WALK_RIGHT, true);
                anim.SetBool(ANIM_WALK_LEFT, false);
            }
            if (!isIdleRight)
            {
                anim.SetBool(ANIM_WALK_LEFT, true);
                anim.SetBool(ANIM_WALK_RIGHT, false);
            }
        }
        if (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.S))
        {
            anim.SetBool(ANIM_WALK_LEFT, false);
            anim.SetBool(ANIM_WALK_RIGHT, false);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (entity.IsPlayer && entity.CurrentHealth != 0)
        {
            if (!playerIsInvincible)
            {
                if (collision.gameObject.tag == "DamageTrigger" || collision.gameObject.tag == "EnemyProjectile")
                {
                    LastCollider = collision;
                    stateMachine.ChangeState<HitState>();
                }
            }
        }

        if (!entity.IsPlayer && entity.CurrentHealth != 0)
        {
            if (!enemyIsInvincible)
            {
                if (collision.gameObject.tag == "Hammer" && entity.CurrentHealth != 0)
                {
                    stateMachine.ChangeState<EnemyHitState>();
                }
            }
        }

        if (collision.gameObject.tag == "SpeedItem")
        {
            entity.TriggerEffect(EEffectType.ON_SPEED_BOOST);
        }

        if (collision.gameObject.tag == "DamageItem")
        {
            entity.TriggerEffect(EEffectType.ON_DAMAGE_BOOST);
        }

        if (collision.gameObject.tag == "ShieldItem")
        {

            if (entity.IsPlayer)
            {
                GainedInvicibility();
                stateMachine.ChangeState<InvincibleState>();
            }

            else if (!entity.IsPlayer)
            {
                EnemyInvincibility(10f);
            }
        }

        if (collision.gameObject.tag == "EmbiggenItem")
        {
            entity.TriggerEffect(EEffectType.ON_SCALE_UP);
            projectileIsBig = true;
            StartCoroutine(ProjectileIsSmall());
        }
    }

    private IEnumerator ProjectileIsSmall()
    {
        yield return new WaitForSeconds(10f);
        projectileIsBig = false;
    }
    public void OnTriggerExit2D(Collider2D collision) { }

    public void GainedInvicibility()
    {
        playerIsInvincible = true;
    }

    public void LostInvicibility()
    {
        playerIsInvincible = false;
    }

    public void EnemyInvincibility(float duration)
    {
        if (invincibilityRoutine != null)
        {
            StopCoroutine(invincibilityRoutine);
        }
        invincibilityRoutine = StartCoroutine(InvincibilityTimer(duration));
    }

    private IEnumerator InvincibilityTimer(float duration)
    {
        enemyIsInvincible = true;
        yield return new WaitForSeconds(duration);
        enemyIsInvincible = false;
        invincibilityRoutine = null;
    }

    public IEnumerator EnemyPatrol()
    {
        anim.SetBool(ANIM_ATTACK_LEFT, false);
        anim.SetBool(ANIM_ATTACK_RIGHT, false);
        while (true)
        {
            Vector2 horizontal = Vector2.right;
            Vector2 vertical = Vector2.up;
            Vector2 currentDirection;

            float timer = 0;
            int enemyDirection;
            float randomMovementTime = UnityEngine.Random.Range(entity.Data.minPatrolTime, entity.Data.minPatrolTime);

            if (UnityEngine.Random.value < 0.5f)
            {
                enemyDirection = -1;
            }
            else
            {
                enemyDirection = 1;
            }

            if (nextDirection)
            {
                currentDirection = horizontal;
            }
            else
            {
                currentDirection = vertical;
            }

            while (timer < randomMovementTime)
            {
                EnemyMoveAnim(enemyDirection, 1);
                rigidBody.MovePosition(rigidBody.position + currentDirection * enemyDirection * entity.Data.speed * Time.fixedDeltaTime);
                timer += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
            nextDirection = !nextDirection;
            EnemyMoveAnim(enemyDirection, 0);
            yield return new WaitForSeconds(UnityEngine.Random.Range(entity.Data.minWaitTime, entity.Data.maxWaitTime));
        }
    }

    public void EnemyMoveAnim(int enemyDirection, int speed)
    {
        anim.SetBool(ANIM_HIT_LEFT, false);
        anim.SetBool(ANIM_HIT_RIGHT, false);

        if (enemyDirection < 0 && speed != 0)
        {
            anim.SetBool(ANIM_WALK_LEFT, true);
            anim.SetBool(ANIM_WALK_RIGHT, false);
        }
        else if (enemyDirection > 0 && speed != 0)
        {
            anim.SetBool(ANIM_WALK_RIGHT, true);
            anim.SetBool(ANIM_WALK_LEFT, false);
        }
        else if (speed == 0)
        {
            anim.SetBool(ANIM_IDLE, true);
            anim.SetBool(ANIM_WALK_LEFT, false);
            anim.SetBool(ANIM_WALK_RIGHT, false);
        }
    }

    public void ChasePlayer()
    {

        GameObject target = GameObject.FindGameObjectWithTag("Player");
        int enemyDirection;
        if (target.transform.position.x < transform.position.x)
        {
            enemyDirection = -1;
        }
        else
        {
            enemyDirection = 1;
        }
        EnemyMoveAnim(enemyDirection, 1);
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, chaseSpeed * Time.deltaTime);
    }

    public void EnemyHitAnim()
    {
        anim.SetBool(ANIM_ATTACK_LEFT, false);
        anim.SetBool(ANIM_ATTACK_RIGHT, false);
        anim.SetBool(ANIM_WALK_LEFT, false);
        anim.SetBool(ANIM_WALK_RIGHT, false);

        int enemyDirection;
        GameObject target = GameObject.FindGameObjectWithTag("Hammer");

        if (target != null && target.transform.position.x < transform.position.x)
        {
            enemyDirection = -1;
        }
        else
        {
            enemyDirection = 1;
        }

        if (enemyDirection > 0)
        {
            anim.SetBool(ANIM_HIT_LEFT, true);
            anim.SetBool(ANIM_HIT_RIGHT, false);
        }
        else if (enemyDirection < 0)
        {
            anim.SetBool(ANIM_HIT_RIGHT, true);
            anim.SetBool(ANIM_HIT_LEFT, false);
        }
    }

    public void EnemyDeathAnim()
    {
        if (entity.CurrentHealth <= 0 && !isEnemyDeathAnimPlayed)
        {
            anim.SetBool(ANIM_DEATH, true);
            isEnemyDeathAnimPlayed = true;
        }
    }
    public void PlayerDeathAnim()
    {
        anim.SetBool(ANIM_HIT_LEFT, false);
        anim.SetBool(ANIM_HIT_RIGHT, false);
        anim.SetBool(ANIM_WALK_LEFT, false);
        anim.SetBool(ANIM_WALK_RIGHT, false);
        anim.SetBool(ANIM_IDLE, false);
        anim.SetBool(ANIM_DEATH, true);
    }

    public void StartProjectileAttack(Vector2 direction)
    {
        if (projectileCoroutine != null)
        {
            return;
        }
        projectileCoroutine = StartCoroutine(ProjectileAttack(direction));
    }
    private IEnumerator ProjectileAttack(Vector2 direction)
    {

        GameObject availableBullet = bulletPool.GetAvailableBullet();
        Rigidbody2D bulletBody = availableBullet.GetComponent<Rigidbody2D>();
        availableBullet.SetActive(true);
        availableBullet.transform.position = transform.position;
        if (projectileIsBig)
        {
            availableBullet.transform.localScale = new Vector3(2, 2, 2);
            Projectile projectile = availableBullet.GetComponent<Projectile>();
            projectile.isProjectileBig = true;

        }
        else
        {
            availableBullet.transform.localScale = Vector3.one;
            Projectile projectile = availableBullet.GetComponent<Projectile>();
            projectile.isProjectileBig = false;
        }
        bulletBody.velocity = direction.normalized * entity.Data.force;

        Collider2D hammerCol = availableBullet.GetComponent<Collider2D>();
        ProjectilesIgnoreChaseTrigger(hammerCol);

        if (gameObject.tag == "Player")
        {
            if (isIdleRight)
            {
                anim.SetBool(ANIM_HAMMER_RIGHT, true);
                yield return new WaitForSeconds(0.5f);
                anim.SetBool(ANIM_HAMMER_RIGHT, false);
            }
            else if (!isIdleRight)
            {
                anim.SetBool(ANIM_HAMMER_LEFT, true);
                yield return new WaitForSeconds(0.5f);
                anim.SetBool(ANIM_HAMMER_LEFT, false);
            }
        }
        projectileCoroutine = null;
    }

    private void ProjectilesIgnoreChaseTrigger(Collider2D collider)
    {
        GameObject[] chaseTriggers = GameObject.FindGameObjectsWithTag("ChaseTrigger");
        foreach (GameObject chaseTrigger in chaseTriggers)
        {
            CircleCollider2D col = chaseTrigger.GetComponent<CircleCollider2D>();
            if (col != null)
            {
                Physics2D.IgnoreCollision(collider, col, true);
            }
        }
    }

    public virtual void OnDestroy()
    {
        entity.OnDeath -= OnDead;
        Destroy(gameObject);
    }
    public void SpiderClones()
    {
        for (int i = 0; i < 2; i++)
        {
            spiderClone = Instantiate(spiderPrefab, transform.position, Quaternion.identity);
            spiderClone.transform.localScale = new Vector2(0.7f, 0.7f);
        }
    }
}