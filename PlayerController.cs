using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Dash / Roll")]
    public float rollForce = 16f;
    public float rollDuration = 0.4f;
    public float rollCooldown = 0.6f;

    [Header("Combat Settings")]
    public float attackCooldown = 0.25f; 
    public float comboResetTime = 0.5f;
    public float attackRange = 2f;
    public float attackOffset = 1f;
    private int comboStep = 0;
    private float lastClickTime;
    private float nextAttackTime; 

    [Header("Detection")]
    public Transform groundCheck;
    public float checkRadius = 0.35f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool isRolling = false;
    private bool canRoll = true;
    public bool isInvulnerable = false;
    private bool isDead = false;
    private Vector3 faceRightScale;
    private Vector3 faceLeftScale;

    private HashSet<string> animatorParams = new HashSet<string>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        faceRightScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        faceLeftScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        if (anim != null)
        {
            foreach (AnimatorControllerParameter param in anim.parameters)
            {
                animatorParams.Add(param.name);
            }
        }
    }

    void Update()
    {
        if (isDead || isRolling) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        SetAnimBool("IsGrounded", isGrounded);
        SetAnimFloat("AirSpeed", rb.velocity.y);

        HandleMovement();
        if (Input.GetButtonDown("Jump") && isGrounded) HandleJump();

        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            HandleAttack();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canRoll && isGrounded) StartCoroutine(RollRoutine());
    }

    void HandleMovement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (Mathf.Abs(moveInput) > 0.1f)
        {
            SetAnimInt("AnimState", 1);
            transform.localScale = (moveInput > 0) ? faceRightScale : faceLeftScale;
        }
        else
        {
            SetAnimInt("AnimState", 0);
        }
    }

    void HandleJump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        SetAnimTrigger("Jump");
    }

    void HandleAttack()
    {
        if (Time.time - lastClickTime > comboResetTime) comboStep = 0;
        comboStep++;
        if (comboStep > 3) comboStep = 1;

        SetAnimTrigger("Attack" + comboStep);

        lastClickTime = Time.time;
        nextAttackTime = Time.time + attackCooldown;

        float attackPush = transform.localScale.x > 0 ? 3f : -3f;
        rb.velocity = new Vector2(attackPush, rb.velocity.y);
    }

    IEnumerator RollRoutine()
    {
        isRolling = true;
        canRoll = false;

        HealthManager health = GetComponent<HealthManager>();
        if (health != null) health.isInvulnerable = true;

        SetAnimTrigger("Roll");

        int playerLayer = LayerMask.NameToLayer("Player");
        int bossLayer = LayerMask.NameToLayer("Boss");

        if (playerLayer != -1 && bossLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, bossLayer, true);

        float dir = transform.localScale.x > 0 ? 1f : -1f;
        rb.velocity = new Vector2(dir * rollForce, 0);

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0;

        yield return new WaitForSeconds(rollDuration);

        if (playerLayer != -1 && bossLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, bossLayer, false);

        rb.gravityScale = originalGravity;
        isRolling = false;

        if (health != null) health.isInvulnerable = false;

        yield return new WaitForSeconds(rollCooldown);
        canRoll = true;
    }

    public void HitEnemy() 
    {
        Vector2 attackPoint = (Vector2)transform.position + new Vector2(transform.localScale.x > 0 ? attackOffset : -attackOffset, 0);
        int bossLayer = LayerMask.GetMask("Boss");
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint, attackRange, bossLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            BossHealth boss = enemy.GetComponent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(1);
                Debug.Log("Hit Boss!");
            }
        }
    }

    public void TakeDamageEffect() { if (isInvulnerable || isDead) return; StartCoroutine(HurtRoutine()); }

    IEnumerator HurtRoutine()
    {
        isInvulnerable = true;
        SetAnimTrigger("Hurt");
        float knockbackDir = transform.localScale.x > 0 ? -6f : 6f;
        rb.velocity = new Vector2(knockbackDir, 6f);
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        for (int i = 0; i < 5; i++)
        {
            sr.color = new Color(1, 1, 1, 0.5f); yield return new WaitForSeconds(0.1f);
            sr.color = Color.white; yield return new WaitForSeconds(0.1f);
        }
        isInvulnerable = false;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        SetAnimTrigger("Death");
        rb.velocity = Vector2.zero;
        rb.simulated = false;
    }

    void SetAnimFloat(string name, float value) { if (animatorParams.Contains(name)) anim.SetFloat(name, value); }
    void SetAnimBool(string name, bool value) { if (animatorParams.Contains(name)) anim.SetBool(name, value); }
    void SetAnimInt(string name, int value) { if (animatorParams.Contains(name)) anim.SetInteger(name, value); }
    void SetAnimTrigger(string name) { if (animatorParams.Contains(name)) anim.SetTrigger(name); }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red; Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
        Gizmos.color = Color.blue;
        Vector2 attackPoint = (Vector2)transform.position + new Vector2(transform.localScale.x > 0 ? attackOffset : -attackOffset, 0);
        Gizmos.DrawWireSphere(attackPoint, attackRange);
    }
}