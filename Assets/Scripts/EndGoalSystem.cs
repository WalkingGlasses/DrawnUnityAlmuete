using System.Collections.Generic;
using UnityEngine;

public class EndGoalSystem
{
    private readonly BoxWorld world;
    private readonly int goalId;

    public bool HasWon { get; private set; }

    public EndGoalSystem(
        BoxWorld world,
        float groundY,
        float zPosition)
    {
        this.world = world;

        Vector3 goalPosition = new Vector3(
            28f,
            groundY + 1.5f,
            zPosition
        );

        goalId = world.CreateEndGoal(
            goalPosition,
            new Vector3(1.5f, 3f, 1f)
        );
    }

    public void Tick()
    {
        if (HasWon)
            return;

        CollisionManager.Instance.CheckCollision(
            goalId,
            CollisionManager.Instance.GetObjectPosition(goalId),
            out List<int> collidingIds
        );

        if (collidingIds.Contains(world.PlayerId))
        {
            HasWon = true;
            Debug.Log("Congratulations! You reached the end goal!");
        }
    }
}