
using System.Collections.Generic;
using UnityEngine;

public class BoxWorld
{
    public List<Matrix4x4> Matrices { get; } =
        new List<Matrix4x4>();

    public int PlayerId { get; private set; } = -1;

    private readonly float width;
    private readonly float height;
    private readonly float depth;

    private int playerMatrixIndex = -1;

    // Keeps each collider ID connected to its rendering matrix.
    private readonly Dictionary<int, int> matrixIndices =
        new Dictionary<int, int>();

    public BoxWorld(float width, float height, float depth)
    {
        this.width = width;
        this.height = height;
        this.depth = depth;
    }

    public void CreatePlayer(Vector3 position)
    {
        PlayerId = AddBox(
            position,
            Quaternion.identity,
            Vector3.one,
            ScaledSize(Vector3.one),
            WorldObjectType.Player
        );

        playerMatrixIndex = Matrices.Count - 1;
    }

    public void CreateGround(
        Vector3 position,
        float groundWidth,
        float groundDepth)
    {
        Vector3 scale = new Vector3(
            groundWidth,
            1f,
            groundDepth
        );

        AddBox(
            position,
            Quaternion.identity,
            scale,
            scale,
            WorldObjectType.Solid
        );
    }

    public void SpawnRandomBoxes(
        int count,
        Vector2 xRange,
        Vector2 yRange,
        float z)
    {
        for (int i = 0; i < count; i++)
        {
            AddRandomBox(xRange, yRange, z);
        }
    }

    public void AddRandomBox(
        Vector2 xRange,
        Vector2 yRange,
        float z)
    {
        Vector3 position = new Vector3(
            Random.Range(xRange.x, xRange.y),
            Random.Range(yRange.x, yRange.y),
            z
        );

        Quaternion rotation = Quaternion.Euler(
            0,
            0,
            Random.Range(0f, 360f)
        );

        Vector3 scale = new Vector3(
            Random.Range(0.5f, 3f),
            Random.Range(0.5f, 3f),
            Random.Range(0.5f, 3f)
        );

        AddBox(
            position,
            rotation,
            scale,
            ScaledSize(scale),
            WorldObjectType.Solid
        );
    }

    // Creates a powerup or another non-solid object.
    public int CreateObject(
        Vector3 position,
        Vector3 scale,
        WorldObjectType objectType)
    {
        return AddBox(
            position,
            Quaternion.identity,
            scale,
            ScaledSize(scale),
            objectType
        );
    }

    public void MovePlayer(Vector3 position)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(
            position,
            Quaternion.identity,
            Vector3.one
        );

        Matrices[playerMatrixIndex] = matrix;

        CollisionManager.Instance.UpdateCollider(
            PlayerId,
            position,
            ScaledSize(Vector3.one)
        );

        CollisionManager.Instance.UpdateMatrix(PlayerId, matrix);
    }

    // Moves an object using its collider ID.

    public void MoveObject(int id, Vector3 position)
    {
        if (!matrixIndices.TryGetValue(id, out int matrixIndex))
            return;

        // Preserve the object's original scale.
        Vector3 scale = Matrices[matrixIndex].lossyScale;

        Matrix4x4 matrix = Matrix4x4.TRS(
            position,
            Quaternion.identity,
            scale
        );

        Matrices[matrixIndex] = matrix;

        CollisionManager.Instance.UpdateCollider(
            id,
            position,
            ScaledSize(scale)
        );

        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }


    // Removes the collider and hides its rendered mesh.
    // We keep the matrix slot so other objects' indices stay valid.
    public void RemoveObject(int id)
    {
        if (!matrixIndices.TryGetValue(id, out int matrixIndex))
            return;

        Matrix4x4 oldMatrix = Matrices[matrixIndex];
        Vector3 position = oldMatrix.GetPosition();

        Matrices[matrixIndex] = Matrix4x4.TRS(
            position,
            Quaternion.identity,
            Vector3.zero
        );

        CollisionManager.Instance.RemoveCollider(id);
        matrixIndices.Remove(id);
    }

    private Vector3 ScaledSize(Vector3 scale)
    {
        return new Vector3(
            width * scale.x,
            height * scale.y,
            depth * scale.z
        );
    }

    private int AddBox(
        Vector3 position,
        Quaternion rotation,
        Vector3 scale,
        Vector3 colliderSize,
        WorldObjectType objectType)
    {
        int id = CollisionManager.Instance.RegisterCollider(
            position,
            colliderSize,
            objectType
        );

        Matrix4x4 matrix = Matrix4x4.TRS(
            position,
            rotation,
            scale
        );

        Matrices.Add(matrix);

        int matrixIndex = Matrices.Count - 1;
        matrixIndices[id] = matrixIndex;

        CollisionManager.Instance.UpdateMatrix(id, matrix);

        return id;
    }
    
    public int CreateObstacle(Vector3 position, Vector3 scale)
    {
        return CreateObject(
            position,
            scale,
            WorldObjectType.Solid
        );
    }
    
    public int CreateInstantKillObstacle(
        Vector3 position,
        Vector3 scale)
    {
        return CreateObject(
            position,
            scale,
            WorldObjectType.InstantKillObstacle
        );
    }
    
    public int CreateEndGoal(Vector3 position, Vector3 scale)
    {
        return CreateObject(
            position,
            scale,
            WorldObjectType.EndGoal
        );
    }
}
