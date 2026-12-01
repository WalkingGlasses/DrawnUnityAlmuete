using System.Collections.Generic;
using UnityEngine;

public class ObstacleSystem
{
    private readonly BoxWorld world;

    private readonly List<int> obstacles = new List<int>();

    public ObstacleSystem(BoxWorld world, float groundY, float zPosition)
    {
        this.world = world;

        float obstacleY = groundY + 0.75f;

        // Obstacle 1
        CreateObstacle(
            new Vector3(-10f, obstacleY, zPosition),
            new Vector3(1.5f, 1.5f, 1f)
        );

        // Obstacle 2
        CreateObstacle(
            new Vector3(0f, obstacleY, zPosition),
            new Vector3(2f, 1.5f, 1f)
        );

        // Obstacle 3
        CreateObstacle(
            new Vector3(12f, obstacleY, zPosition),
            new Vector3(1.5f, 2f, 1f)
        );
        
        // Instant-kill obstacle 1
        CreateInstantKillObstacle(
            new Vector3(6f, groundY + 0.5f, zPosition),
            new Vector3(1f, 1f, 1f)
        );

        // Instant-kill obstacle 2
        CreateInstantKillObstacle(
            new Vector3(18f, groundY + 1f, zPosition),
            new Vector3(1.5f, 2f, 1f)
        );
    }

    private void CreateObstacle(Vector3 position, Vector3 scale)
    {
        int id = world.CreateObstacle(position, scale);

        obstacles.Add(id);
    }
    
    private void CreateInstantKillObstacle(
        Vector3 position,
        Vector3 scale)
    {
        int id = world.CreateInstantKillObstacle(
            position,
            scale
        );

        obstacles.Add(id);
    }
}