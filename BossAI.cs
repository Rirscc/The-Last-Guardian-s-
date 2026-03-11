using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossAI : MonoBehaviour
{
    [Header("Encounter Settings")]
    public bool canAct = false;

    [Header("Basic Settings")]
    public float moveSpeed = 3f;
    public float attackRange = 2f;
    public float stoppingDistance = 2.5f;
    public float attackCooldown = 2f;
    public int damage = 1;

    [Header("Dash Settings")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.3f;
    public float playerHeightOffset = 1.0f;

    [Header("Knife Settings")]
    public GameObject knifePrefab;
    public float knifeSpeed = 15f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private bool isAttacking = false;
    private bool isDashing = false;
    private float nextAttackTime;
    private HashSet<string> animatorParams = new HashSet<string>();

    void Start()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        
        rb.mass = 10f;
        rb.drag = 5f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (anim != null)
        {
            foreach (AnimatorControllerParameter param in anim.parameters)
                animatorParams.Add(param.name);
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {

            float lookDir = transform.localScale.x > 0 ? -1f : 1f;


            Vector2 scanPos = (Vector2)transform.position + new Vector2(lookDir * 0.8f, 0.5f);
            Vector2 scanArea = new Vector2(1.2f, 1.5f);

            Collider2D hitPlayer = Physics2D.OverlapBox(scanPos, scanArea, 0, LayerMask.GetMask("Player"));

            if (hitPlayer != null)
            {
                HandleDamage(hitPlayer.gameObject);
            }
        }
    }

    void Update()
    {

        if (!canAct || player == null || isAttacking || isDashing) return;

        float distance = Vector2.Distance(transform.position, player.position);
        Flip();

        if (Time.time >= nextAttackTime)
        {
            if (distance > 10f) StartCoroutine(ThrowKnifeAttack());
            else if (distance <= attackRange) StartCoroutine(RandomAttackRoutine());
            else MoveLogic(distance);
        }
        else
        {
            MoveLogic(distance);
        }
    }

    IEnumerator DashAttack()
    {
        isAttacking = true;
        sr.color = Color.red;
        rb.velocity = Vector2.zero;


        float timer = 0.4f;
        while (timer > 0)
        {
            Flip();
            timer -= Time.deltaTime;
            yield return null;
        }

        float lockedDashDir = (player.position.x > transform.position.x) ? 1f : -1f;
        transform.localScale = new Vector3(lockedDashDir > 0 ? -Mathf.Abs(transform.localScale.x) : Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        sr.color = Color.white;
        isDashing = true;

        float elapsed = 0;
        while (elapsed < dashDuration && isDashing) 
        {
            rb.velocity = new Vector2(lockedDashDir * dashSpeed, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }

        rb.velocity = Vector2.zero;
        isDashing = false;
        yield return new WaitForSeconds(0.5f);
        FinishAttack();
    }

    IEnumerator ThrowKnifeAttack()
    {
        isAttacking = true;
        sr.color = Color.yellow;
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(0.6f);

        if (knifePrefab != null)
        {
            GameObject knife = Instantiate(knifePrefab, transform.position, Quaternion.identity);
            Vector3 targetPos = player.position + new Vector3(0, playerHeightOffset, 0);
            Vector2 dir = (targetPos - transform.position).normalized;

            Rigidbody2D knifeRb = knife.GetComponent<Rigidbody2D>();
            if (knifeRb != null) knifeRb.velocity = dir * knifeSpeed;

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            knife.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        sr.color = Color.white;
        yield return new WaitForSeconds(0.4f);
        FinishAttack();
    }

    IEnumerator MeleeAttack()
    {
        isAttacking = true;
        SetAnimTrigger("Attack");
        yield return new WaitForSeconds(1.0f);
        FinishAttack();
    }

    public void DealDamage() 
    {
        if (player == null) return;
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= attackRange + 1f)
            player.GetComponent<HealthManager>()?.TakeDamage(damage);
    }

    void MoveLogic(float distance)
    {
        if (distance <= stoppingDistance)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            SetAnimInt("AnimState", 0);
        }
        else
        {
            Vector2 target = new Vector2(player.position.x, rb.position.y);
            Vector2 newPos = Vector2.MoveTowards(rb.position, target, moveSpeed * Time.deltaTime);
            rb.MovePosition(newPos);
            SetAnimInt("AnimState", 1);
        }
    }

    void FinishAttack()
    {
        isAttacking = false;
        isDashing = false;
        sr.color = Color.white;
        nextAttackTime = Time.time + attackCooldown;
        SetAnimInt("AnimState", 0);
    }

    IEnumerator RandomAttackRoutine()
    {
        int attackType = Random.Range(0, 3);
        if (attackType == 0) StartCoroutine(MeleeAttack());
        else if (attackType == 1) StartCoroutine(ThrowKnifeAttack());
        else StartCoroutine(DashAttack());
        yield return null;
    }

    void Flip()
    {
        if (player == null) return;
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDashing) HandleDamage(collision.gameObject);
    }

    void HandleDamage(GameObject obj)
    {
        if (obj.CompareTag("Player"))
        {
            HealthManager hm = obj.GetComponent<HealthManager>();
            if (hm != null && !hm.isInvulnerable)
            {
                hm.TakeDamage(damage);
                isDashing = false; 
                rb.velocity = Vector2.zero;
            }
        }
    }

    void OnDrawGizmos()
    {
        float lookDir = transform.localScale.x > 0 ? -1f : 1f;
        Vector2 scanPos = (Vector2)transform.position + new Vector2(lookDir * 0.8f, 0.5f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(scanPos, new Vector2(1.2f, 1.5f));
    }

    void SetAnimTrigger(string name) { if (animatorParams.Contains(name)) anim.SetTrigger(name); }
    void SetAnimInt(string name, int value) { if (animatorParams.Contains(name)) anim.SetInteger(name, value); }
}