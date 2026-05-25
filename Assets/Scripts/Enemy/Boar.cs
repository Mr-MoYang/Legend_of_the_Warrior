using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boar : Enemy
{
    protected override void Awake()
    {
        base.Awake();
        patrolState = new BoarPatrolState();
        chaseState = new BaseChaseState();
    }

    protected override void Init()
    {
        _capsuleCollider = GetComponentInChildren<CapsuleCollider2D>();
        _physicsCheck = GetComponentInParent<PhysicsCheck>();
        _character = GetComponentInChildren<Character>();
        currentSpeed = normalSpeed;

        // waitTimeCounter = waitTime;
        _rigidbody2D = GetComponentInParent<Rigidbody2D>();
        _animator = GetComponentInParent<Animator>();
        _transform = GetComponent<Transform>();
    }
}
