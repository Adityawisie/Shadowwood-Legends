using UnityEngine;

public class player : Entity
{
     [SerializeField] private float jumpForce = 8f;
    private float xinput;
    private bool canJump = true;
    [Header("Movement Details")]
    [SerializeField] protected float speed = 2.5f;
    protected override void Update()
    {
        base.Update();
        HandleInput();
    }

    private void HandleInput()
    {
        xinput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            HandleAttack();
        }
    }
    protected override void Handlemovement()
    {
        if (canmove)
            rb.linearVelocity = new Vector2(xinput * speed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
    private void Jump()
    {
        if (isGrounded && canJump)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }
    public override void EnableJumpMovement(bool enable)
    {
        canmove = enable;
        canJump = enable;
    }
    protected override void Die()
    {
        base.Die();
        UI.instance.EnableGameOverUI();
    }
}
