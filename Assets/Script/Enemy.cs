using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    private int currentHP;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;
    public bool disableFlip;

    [Header("Death Effect")]
    public GameObject deathEffectPrefab;

    public void Setup(EnemyData enemyData)
    {
        data = enemyData;
        currentHP = data.maxHP;
    }

    private void Awake()
{
    rb = GetComponent<Rigidbody2D>();
    sprite = GetComponent<SpriteRenderer>();

    anim = GetComponentInChildren<Animator>();
}

    private void Start()
    {
        if (data != null)
            currentHP = data.maxHP;
        else
            Debug.LogError(gameObject.name + " ไม่มี EnemyData");

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    private void FixedUpdate()
    {
        if (player == null || data == null)
            return;

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = dir * data.speed;

        // Animation Run
        if (anim != null)
        {
            anim.SetBool("Run", rb.linearVelocity.magnitude > 0.1f);
        }

        if (sprite != null && !disableFlip)
        {
            sprite.flipX = player.position.x < transform.position.x;
        }
    }

    public void TakeDamage(int amount)
    {
        if (data == null) return;

        currentHP -= amount;

        // Animation Hit
        if (anim != null)
        {
            anim.SetTrigger("Hit");
        }
        StartCoroutine(HitFlash());

        if (currentHP <= 0)
        {
            Die();
        }
    }
    IEnumerator HitFlash()
{
    sprite.color = Color.red;

    yield return new WaitForSeconds(0.1f);

    sprite.color = Color.white;
}

    private void Die()
    {
        // Animation Death
        if (anim != null)
        {
            anim.SetTrigger("Death");
        }

        if (deathEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 0.5f);
        }

        if (GameManager.Instance != null)
        {
            if (GameplayManager.Instance != null)
            {
                GameplayManager.Instance.AddRunCoins(data.coinDrop);
            }
        }

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.EnemyDefeated();
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (data == null) return;

        PlayerController playerController =
            collision.gameObject.GetComponent<PlayerController>();

        if (playerController != null)
        {
            // Animation Attack
            if (anim != null)
            {
                anim.SetTrigger("Attack");
            }

            playerController.TakeDamage(data.damage);
        }
    }
}