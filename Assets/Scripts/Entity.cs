using UnityEngine;
using System.Collections;

public class Entity : MonoBehaviour
{
     protected Animator anim;
    protected Rigidbody2D rb;
    protected Collider2D col;
    protected SpriteRenderer sr;
    [Header("Health")]
    [SerializeField] protected int maxHealth = 100;
    [SerializeField] protected int currentHealth;
    [SerializeField] private Material damgageMaterial;
    [SerializeField] private float damageFlashDuration = 0.2f;
    private Coroutine damageFlashCoroutine;
    [Header("Attack Details")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask WhatIsTarget;
    [Header("Collision details")]
    [SerializeField] private float groundCheck;
    protected bool isGrounded;
    [SerializeField] private LayerMask groundLayer;

    //facing direction details
    protected int facingDirection = 1;
    protected bool canmove = true;
    protected bool facingRight = true;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        col = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
    }
    // Update is called once per frame
    protected virtual void Update()
    {
        Handlemovement();
        HandleAnimations();
        Handleflip();
        HandleCollisions();
    }
    public void DamageTargets()
    {
        Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, WhatIsTarget);
        foreach (Collider2D enemy in enemyColliders)
        {
            Entity entitytarget = enemy.GetComponent<Entity>();
            entitytarget.TakeDamage();
        }
    }
    private void TakeDamage()
    {
        currentHealth -= 1;
        playDamageFeedback();
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void playDamageFeedback()
    {
        if (damageFlashCoroutine != null)
        {
            StopCoroutine(damageFlashCoroutine);
        }
        damageFlashCoroutine = StartCoroutine(DamageFeedback());
    }
    private IEnumerator DamageFeedback()
    {
        Material orignalMaterial = sr.material;
        sr.material = damgageMaterial;
        yield return new WaitForSeconds(damageFlashDuration);
        sr.material = orignalMaterial;
    }
    protected virtual void Die()
    {
        anim.enabled = false;
        col.enabled = false;
        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
        Destroy(gameObject, 2f);
    }
    public virtual void EnableJumpMovement(bool enable)
    {
        canmove = enable;
    }
    protected void HandleAnimations()
    {
        anim.SetFloat("xVelocity",rb.linearVelocity.x);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }
 
    protected virtual void HandleAttack()
    {
        if(isGrounded)
        {
            anim.SetTrigger("attack");
        }
        
    }
   
    protected virtual void Handlemovement()
    {
    }   
    protected virtual void HandleCollisions()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheck, LayerMask.GetMask("Ground"));
    }
    protected virtual void Handleflip()
    {
        if(rb.linearVelocity.x > 0 && !facingRight)
        {
            flip();
        }
        else if(rb.linearVelocity.x < 0 && facingRight)
        {
            flip();
        }
    }
    public void flip()
    {
        transform.Rotate(0f, 180f, 0f);
        facingRight = !facingRight;
        facingDirection *= -1;
    }
    private void OnDrawGizmos()
    {

        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheck));
        if (attackPoint != null)
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

}
