
using System.Collections.Generic;
using UnityEngine;

public class EnemySystem
{
    private class Enemy
    {
        public int id;
        public Vector3 position;
        public float minX;
        public float maxX;
        public float direction;
        public float speed;
    }

    private readonly BoxWorld world;
    private readonly PlayerController player;
    private readonly List<Enemy> enemies = new List<Enemy>();

    private int maxHP = 3;
    private int currentHP = 3;

    private float damageCooldown = 1f;
    private float damageTimer = 0f;

    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;
    public bool IsGameOver => currentHP <= 0;

    public EnemySystem(
        BoxWorld world,
        PlayerController player,
        float groundY,
        float zPosition)
    {
        this.world = world;
        this.player = player;

        float enemyY = groundY + 1.5f;

        CreateEnemy(-14f, enemyY, zPosition, -18f, -10f);
        CreateEnemy(6f, enemyY, zPosition, 2f, 10f);
        CreateEnemy(20f, enemyY, zPosition, 16f, 24f);
    }

    private void CreateEnemy(
        float x,
        float y,
        float z,
        float minX,
        float maxX)
    {
        Vector3 spawnPosition = new Vector3(x, y, z);

        int id = world.CreateObject(
            spawnPosition,
            Vector3.one,
            WorldObjectType.Enemy
        );

        enemies.Add(new Enemy
        {
            id = id,
            position = spawnPosition,
            minX = minX,
            maxX = maxX,
            direction = 1f,
            speed = 2f
        });
    }

    public void Tick(float deltaTime, bool playerIsInvincible)
    {
        if (IsGameOver)
            return;

        if (damageTimer > 0f)
            damageTimer -= deltaTime;

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];

            MoveEnemy(enemy, deltaTime);

            if (CheckPlayerContact(enemy))
            {
                if (playerIsInvincible)
                {
                    KillEnemy(enemy.id);
                }
                else if (damageTimer <= 0f)
                {
                    DamagePlayer();
                }
            }
        }
    }

    private void MoveEnemy(Enemy enemy, float deltaTime)
    {
        float nextX =
            enemy.position.x +
            enemy.direction * enemy.speed * deltaTime;

        if (nextX <= enemy.minX || nextX >= enemy.maxX)
        {
            enemy.direction *= -1f;
            return;
        }

        Vector3 nextPosition = enemy.position;
        nextPosition.x = nextX;

        bool blocked =
            CollisionManager.Instance.CheckSolidCollision(
                enemy.id,
                nextPosition,
                out _
            );

        if (blocked)
        {
            enemy.direction *= -1f;
            return;
        }

        enemy.position = nextPosition;
        world.MoveObject(enemy.id, enemy.position);
    }

    private bool CheckPlayerContact(Enemy enemy)
    {
        CollisionManager.Instance.CheckCollision(
            enemy.id,
            enemy.position,
            out List<int> collidingIds
        );

        return collidingIds.Contains(world.PlayerId);
    }

    private void DamagePlayer()
    {
        currentHP--;
        damageTimer = damageCooldown;

        Debug.Log("Player hit! HP: " + currentHP);

        if (IsGameOver)
        {
            Debug.Log("Player defeated! Game Over.");
        }
    }

    public bool IsEnemy(int id)
    {
        return enemies.Exists(enemy => enemy.id == id);
    }

    public void KillEnemy(int id)
    {
        int index = enemies.FindIndex(enemy => enemy.id == id);

        if (index < 0)
            return;

        world.RemoveObject(id);
        enemies.RemoveAt(index);

        Debug.Log("Enemy defeated!");
    }
}
