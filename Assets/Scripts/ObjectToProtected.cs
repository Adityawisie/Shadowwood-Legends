using UnityEngine;
using UnityEngine.Tilemaps;

public class ObjectToProtected : Entity
{
    [SerializeField] private Transform player;
    protected override void Awake()
    {
        base.Awake();
        player = FindFirstObjectByType<player>().transform;
    }
    protected override void Update()
    {
        Handleflip();
    }
    protected override void Handleflip()
    {
        if (player == null) return;
        if (player.transform.position.x > transform.position.x && !facingRight)
        {
            flip();
        }
        else if (player.transform.position.x < transform.position.x && facingRight)
        {
            flip();
        }
    }   
    protected override void Die()
    {
        base.Die();
        UI.instance.EnableGameOverUI();
    }
    
}
