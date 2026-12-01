using System.Collections.Generic;
using UnityEngine;

// Reads input, applies gravity, handles jumping,
// and moves the player against CollisionManager.
public class PlayerController
{
    private readonly BoxWorld world;
    private readonly PlayerCameraFollow cameraFollow;

    private readonly float speed;
    private readonly float gravity;
    
    
    private float facingDirection = 1f;

    public Vector3 Position => position;

    public float FacingDirection => facingDirection;


    [Header("Jump Settings")]
    private readonly float jumpVelocity = 12f;
    private readonly float risingGravityMultiplier = 1.5f;
    private readonly float fallingGravityMultiplier = 0.55f;

    private Vector3 position;
    private Vector3 velocity;
    private bool isGrounded;

    public PlayerController(
        BoxWorld world,
        PlayerCameraFollow cameraFollow,
        Vector3 startPosition,
        float speed,
        float gravity)
    {
        this.world = world;
        this.cameraFollow = cameraFollow;
        this.speed = speed;
        this.gravity = gravity;

        position = startPosition;
    }

    public void Tick(float deltaTime)
    {
        if (IsDead)
            return;
        
        HandleJump();

        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);
        MoveVertical(deltaTime);

        world.MovePlayer(position);
        cameraFollow?.SetPlayerPosition(position);
        CheckInstantKillCollision();
    }
    
    private void CheckInstantKillCollision()
    {
        CollisionManager.Instance.CheckCollision(
            world.PlayerId,
            position,
            out List<int> collidingIds
        );

        foreach (int id in collidingIds)
        {
            if (CollisionManager.Instance.GetObjectType(id)
                == WorldObjectType.InstantKillObstacle)
            {
                IsDead = true;

                Debug.Log("Player touched an instant-kill obstacle!");

                return;
            }
        }
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = jumpVelocity;
            isGrounded = false;
        }
    }

    private void ApplyGravity(float deltaTime)
    {
        if (isGrounded)
        {
            velocity.y = 0f;
            return;
        }

        // Apply stronger gravity while rising,
        // and weaker gravity while falling.
        if (velocity.y > 0f)
        {
            velocity.y -= gravity * risingGravityMultiplier * deltaTime;
        }
        else
        {
            velocity.y -= gravity * fallingGravityMultiplier * deltaTime;
        }
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0f;

        if (Input.GetKey(KeyCode.A))
            input -= 1f;

        if (Input.GetKey(KeyCode.D))
            input += 1f;
        
        if (input < 0)
            facingDirection = -1f;
        else if (input > 0)
            facingDirection = 1f;

        // Movement is half as fast while airborne.
        float movementMultiplier = isGrounded ? 1f : 0.5f;

        Vector3 target = position;
        target.x += input * speed * movementMultiplier * deltaTime;

        if (!IsBlocked(target))
        {
            position.x = target.x;
        }
    }

    private void MoveVertical(float deltaTime)
    {
        Vector3 target = position;
        target.y += velocity.y * deltaTime;

        if (IsBlocked(target))
        {
            // Only landing while moving downward makes us grounded.
            if (velocity.y < 0f)
            {
                isGrounded = true;
            }

            velocity.y = 0f;
        }
        else
        {
            position.y = target.y;
            isGrounded = false;
        }
    }

    private bool IsBlocked(Vector3 proposedPosition)
    {
        return CollisionManager.Instance.CheckSolidCollision(
            world.PlayerId,
            proposedPosition,
            out _
        );
    }
    
    public bool IsDead { get; private set; }
}
