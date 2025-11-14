using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class Enemy : Entity
{
    [Header("Movement Details")]
    [SerializeField]protected float speed = 2.5f;
    private bool playerDectected;
    protected override void Update()
    {
        base.Update();
        HandleAttack();
    }
        protected override void HandleAttack()
    {
        if (playerDectected)
        {
            anim.SetTrigger("attack");
        }
    }
    protected override void Handlemovement()
    {
        if (canmove)
            rb.linearVelocity = new Vector2(facingDirection * speed, rb.linearVelocity.y);

        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
    protected override void HandleCollisions()
    {
        base.HandleCollisions();
        playerDectected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, WhatIsTarget);
    }
    protected override void Die()
    {
        base.Die();
        UI.instance.UpdateKillCount();
    }
}
