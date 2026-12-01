
using System.Collections.Generic;
using UnityEngine;

// A box described by its center and size.
public class AABBBounds
{
    public Vector3 Center { get; private set; }
    public Vector3 Size { get; private set; }
    public Vector3 Extents { get; private set; }
    public Vector3 Min { get; private set; }
    public Vector3 Max { get; private set; }

    public int ID { get; private set; }
    public WorldObjectType ObjectType { get; private set; }
    public Matrix4x4 Matrix { get; set; }

    public AABBBounds(
        Vector3 center,
        Vector3 size,
        int id,
        WorldObjectType objectType)
    {
        ID = id;
        ObjectType = objectType;
        UpdateBounds(center, size);
    }

    public void UpdateBounds(Vector3 center, Vector3 size)
    {
        Center = center;
        Size = size;
        Extents = size * 0.5f;
        Min = center - Extents;
        Max = center + Extents;
    }

    public bool Intersects(AABBBounds other)
    {
        return !(Max.x < other.Min.x || Min.x > other.Max.x ||
                 Max.y < other.Min.y || Min.y > other.Max.y ||
                 Max.z < other.Min.z || Min.z > other.Max.z);
    }
}

// Central manager for our custom AABB collision system.
public class CollisionManager : MonoBehaviour
{
    private static CollisionManager _instance;

    public static CollisionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("CollisionManager");
                _instance = go.AddComponent<CollisionManager>();
                DontDestroyOnLoad(go);
            }

            return _instance;
        }
    }

    private readonly Dictionary<int, AABBBounds> _colliders =
        new Dictionary<int, AABBBounds>();

    private int nextID = 0;

    public int RegisterCollider(
        Vector3 center,
        Vector3 size,
        WorldObjectType objectType)
    {
        int id = nextID++;

        _colliders[id] = new AABBBounds(
            center,
            size,
            id,
            objectType
        );

        return id;
    }

    public void UpdateCollider(int id, Vector3 center, Vector3 size)
    {
        if (_colliders.TryGetValue(id, out AABBBounds bounds))
        {
            bounds.UpdateBounds(center, size);
        }
    }

    public void RemoveCollider(int id)
    {
        _colliders.Remove(id);
    }

    public void UpdateMatrix(int id, Matrix4x4 matrix)
    {
        if (_colliders.TryGetValue(id, out AABBBounds bounds))
        {
            bounds.Matrix = matrix;
        }
    }

    // Checks overlap against every registered object.
    public bool CheckCollision(
        int id,
        Vector3 newCenter,
        out List<int> collidingIds)
    {
        return CheckCollisionInternal(
            id,
            newCenter,
            false,
            out collidingIds
        );
    }

    // Checks only objects that should physically block movement.
    public bool CheckSolidCollision(
        int id,
        Vector3 newCenter,
        out List<int> collidingIds)
    {
        return CheckCollisionInternal(
            id,
            newCenter,
            true,
            out collidingIds
        );
    }

    private bool CheckCollisionInternal(
        int id,
        Vector3 newCenter,
        bool solidsOnly,
        out List<int> collidingIds)
    {
        collidingIds = new List<int>();

        if (!_colliders.TryGetValue(id, out AABBBounds current))
            return false;

        AABBBounds temp = new AABBBounds(
            newCenter,
            current.Size,
            -1,
            WorldObjectType.Player
        );

        foreach (var pair in _colliders)
        {
            if (pair.Key == id)
                continue;

            AABBBounds other = pair.Value;

            if (solidsOnly &&
                other.ObjectType != WorldObjectType.Solid)
            {
                continue;
            }

            if (temp.Intersects(other))
            {
                collidingIds.Add(pair.Key);
            }
        }

        return collidingIds.Count > 0;
    }

    public WorldObjectType GetObjectType(int id)
    {
        if (_colliders.TryGetValue(id, out AABBBounds bounds))
        {
            return bounds.ObjectType;
        }

        return WorldObjectType.Solid;
    }

    public Vector3 GetObjectPosition(int id)
    {
        if (_colliders.TryGetValue(id, out AABBBounds bounds))
        {
            return bounds.Center;
        }

        return Vector3.zero;
    }

    public Matrix4x4 GetMatrix(int id)
    {
        if (_colliders.TryGetValue(id, out AABBBounds bounds))
        {
            return bounds.Matrix;
        }

        return Matrix4x4.identity;
    }
}
