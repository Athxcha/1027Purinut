using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Character Data")]
    private CharacterData data;

    private int currentHP;
    private int damage;
    private float speed;

    [Header("Movement")]
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("SPUM Animation")]
    public SPUM_Prefabs spumPrefab;
    private PlayerState currentState = PlayerState.IDLE;
    public Dictionary<PlayerState, int> animationIndex = new Dictionary<PlayerState, int>();

    [Header("Attack")]
    public float attackRange = 1.2f;
    public float attackDelay = 0.35f;

    [Header("Attack Sound")]
    public AudioClip attackSound;

    [Header("Double Tap")]
    public float doubleTapTime = 0.3f;
    [Header("Swipe Move")]
    public float swipeMoveTime = 0.5f;

    private float lastTapTime;

    private bool isAction = false;
    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spumPrefab == null)
            spumPrefab = GetComponentInChildren<SPUM_Prefabs>();
    }

    private void Start()
    {
        InitAnimation();
    }

    public void Setup(CharacterData characterData)
    {
        data = characterData;

        currentHP = data.maxHP;
        damage = data.damage;
        speed = data.speed;

        GameplayUI.Instance.UpdateHP(currentHP, data.maxHP);
    }

    private void InitAnimation()
    {
        if (spumPrefab == null) return;

        if (!spumPrefab.allListsHaveItemsExist())
            spumPrefab.PopulateAnimationLists();

        spumPrefab.OverrideControllerInit();

        foreach (PlayerState state in Enum.GetValues(typeof(PlayerState)))
        {
            if (!animationIndex.ContainsKey(state))
                animationIndex.Add(state, 0);
        }

        spumPrefab.PlayAnimation(PlayerState.IDLE, 0);
    }

    private void Update()
    {
        if (isDead) return;

        HandleAnimation();
    }

    private void FixedUpdate()
    {
        if (isDead || isAction)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * speed;
    }

    public void SwipeMoveLeft()
    {
        if (isAction || isDead) return;

        moveInput = Vector2.left;
        FlipLeft();

        StopCoroutine(nameof(StopMove));
        StartCoroutine(StopMove());
    }

    public void SwipeMoveRight()
    {
        if (isAction || isDead) return;

        moveInput = Vector2.right;
        FlipRight();

        StopCoroutine(nameof(StopMove));
        StartCoroutine(StopMove());
    }

    public void SwipeUp()
    {
        if (isAction || isDead) return;

        moveInput = Vector2.up;

        StopCoroutine(nameof(StopMove));
        StartCoroutine(StopMove());
    }

    public void SwipeDown()
    {
        if (isAction || isDead) return;

        moveInput = Vector2.down;

        StopCoroutine(nameof(StopMove));
        StartCoroutine(StopMove());
    }

    private IEnumerator StopMove()
{
    yield return new WaitForSeconds(swipeMoveTime);

    moveInput = Vector2.zero;
}

    public void DoubleTapAttack()
    {
        if (isAction || isDead) return;

        float currentTime = Time.time;

        if (currentTime - lastTapTime <= doubleTapTime)
        {
            StartCoroutine(Attack());
        }

        lastTapTime = currentTime;
    }

    public void SwipeMove(Vector2 direction)
    {
        if (isAction || isDead) return;

        moveInput = direction.normalized;

        if (moveInput.x > 0)
            FlipRight();
        else if (moveInput.x < 0)
            FlipLeft();

        StopCoroutine(nameof(StopMove));
        StartCoroutine(StopMove());
    }

    private void HandleAnimation()
    {
        if (isAction || isDead) return;

        if (moveInput.sqrMagnitude > 0.01f)
            ChangeState(PlayerState.MOVE);
        else
            ChangeState(PlayerState.IDLE);
    }

    private IEnumerator Attack()
    {
        isAction = true;

        rb.linearVelocity = Vector2.zero;

        ChangeState(PlayerState.ATTACK);

        // เล่นเสียงโจมตี
        if (attackSound != null)
            SFXManager.Instance.PlaySFX(attackSound);

        yield return new WaitForSeconds(attackDelay);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        yield return new WaitForSeconds(0.2f);

        isAction = false;

        ChangeState(PlayerState.IDLE);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHP -= amount;

        if (currentHP < 0)
            currentHP = 0;

        GameplayUI.Instance.UpdateHP(currentHP, data.maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        isAction = true;

        rb.linearVelocity = Vector2.zero;

        ChangeState(PlayerState.DEATH);

        Debug.Log("Player Dead");

        if (GameplayManager.Instance != null)
        {
            GameplayManager.Instance.PlayerDead();
        }
    }

    private void ChangeState(PlayerState newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        spumPrefab.PlayAnimation(currentState, 0);
    }

    private void FlipRight()
    {
        if (spumPrefab != null)
            spumPrefab.transform.localScale = new Vector3(-1, 1, 1);
    }

    private void FlipLeft()
    {
        if (spumPrefab != null)
            spumPrefab.transform.localScale = new Vector3(1, 1, 1);
    }

    public void SetAnimationIndex(PlayerState state, int index)
    {
        if (animationIndex.ContainsKey(state))
            animationIndex[state] = index;
        else
            animationIndex.Add(state, index);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}