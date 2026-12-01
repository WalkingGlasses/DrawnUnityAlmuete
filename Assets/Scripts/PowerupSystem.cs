
using System.Collections.Generic;
using UnityEngine;

public class PowerupSystem
{
    private class Fireball
    {
        public int id;
        public Vector3 position;
        public Vector3 direction;
        public float lifetime;
    }

    private readonly BoxWorld world;
    private readonly PlayerController player;
    private readonly EnemySystem enemies;

    private readonly List<Fireball> fireballs =
        new List<Fireball>();

    private float fireballSpeed = 12f;
    private float fireballLifetime = 3f;

    private Vector3 fireballScale =
        new Vector3(0.35f, 0.35f, 0.35f);

    private float invincibilityDuration = 5f;
    private float invincibilityTimer;

    public bool HasFireball { get; private set; }
    public int ExtraLives { get; private set; }
    public bool IsInvincible => invincibilityTimer > 0f;

    public PowerupSystem(
        BoxWorld world,
        PlayerController player,
        float groundY,
        float zPosition,
        EnemySystem enemies)
    {
        this.world = world;
        this.player = player;
        this.enemies = enemies;

        float pickupY = groundY + 1.5f;

        // Fireball pickup
        world.CreateObject(
            new Vector3(-8f, pickupY, zPosition),
            Vector3.one * 0.7f,
            WorldObjectType.FireballPickup
        );

        // Extra-life pickup
        world.CreateObject(
            new Vector3(8f, pickupY, zPosition),
            Vector3.one * 0.7f,
            WorldObjectType.ExtraLifePickup
        );

        // Invincibility pickup
        world.CreateObject(
            new Vector3(16f, pickupY, zPosition),
            Vector3.one * 0.7f,
            WorldObjectType.InvincibilityPickup
        );
    }

    public void Tick(float deltaTime)
    {
        CheckPickups();
        UpdateInvincibility(deltaTime);
        HandleFireballInput();
        UpdateFireballs(deltaTime);
    }

    private void CheckPickups()
    {
        CollisionManager.Instance.CheckCollision(
            world.PlayerId,
            player.Position,
            out List<int> collidingIds
        );

        foreach (int id in collidingIds)
        {
            WorldObjectType type =
                CollisionManager.Instance.GetObjectType(id);

            switch (type)
            {
                case WorldObjectType.FireballPickup:

                    HasFireball = true;
                    world.RemoveObject(id);

                    Debug.Log("Fireball ability unlocked!");
                    break;

                case WorldObjectType.ExtraLifePickup:

                    ExtraLives++;
                    world.RemoveObject(id);

                    Debug.Log(
                        "Extra life collected! Total: " + ExtraLives
                    );
                    break;

                case WorldObjectType.InvincibilityPickup:

                    invincibilityTimer = invincibilityDuration;
                    world.RemoveObject(id);

                    Debug.Log("Invincibility activated!");
                    break;
            }
        }
    }

    private void UpdateInvincibility(float deltaTime)
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= deltaTime;

            if (invincibilityTimer < 0f)
                invincibilityTimer = 0f;
        }
    }

    private void HandleFireballInput()
    {
        if (!HasFireball)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            ShootFireball();
        }
    }

    private void ShootFireball()
    {
        Vector3 direction =
            Vector3.right * player.FacingDirection;

        Vector3 spawnPosition =
            player.Position + direction * 0.8f;

        int id = world.CreateObject(
            spawnPosition,
            fireballScale,
            WorldObjectType.FireballProjectile
        );

        Fireball fireball = new Fireball
        {
            id = id,
            position = spawnPosition,
            direction = direction,
            lifetime = fireballLifetime
        };

        fireballs.Add(fireball);

        Debug.Log("Fireball fired!");
    }

    
    private void UpdateFireballs(float deltaTime)
    {
        for (int i = fireballs.Count - 1; i >= 0; i--)
        {
            Fireball fireball = fireballs[i];
            fireball.lifetime -= deltaTime;

            Vector3 nextPosition =
                fireball.position +
                fireball.direction * fireballSpeed * deltaTime;

            CollisionManager.Instance.CheckCollision(
                fireball.id,
                nextPosition,
                out List<int> collidingIds
            );

            bool shouldRemove = false;

            foreach (int hitId in collidingIds)
            {
                WorldObjectType type =
                    CollisionManager.Instance.GetObjectType(hitId);

                if (type == WorldObjectType.Enemy)
                {
                    enemies.KillEnemy(hitId);
                    shouldRemove = true;
                    break;
                }

                if (type == WorldObjectType.Solid)
                {
                    shouldRemove = true;
                    break;
                }
            }

            if (shouldRemove || fireball.lifetime <= 0f)
            {
                world.RemoveObject(fireball.id);
                fireballs.RemoveAt(i);
                continue;
            }

            fireball.position = nextPosition;
            world.MoveObject(fireball.id, fireball.position);
        }
    }
}
