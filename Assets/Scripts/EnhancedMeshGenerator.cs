using System.Collections.Generic;
using UnityEngine;

// Only job: read Inspector settings, build the pieces (mesh, world, player, renderer),
// and drive them from Start()/Update(). See GameplaySystems_README.md for how they fit together.
public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Rendering")]
    public Material material;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Player")]
    public float movementSpeed = 5f;
    public float gravity = 9.8f;

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("World Layout")]
    [Tooltip("Player, ground, and random boxes all share this Z so the scene stays on one plane.")]
    public float constantZPosition = 0f;
    public float minX = -50f;
    public float maxX = 50f;
    public float minY = -50f;
    public float maxY = 50f;
    
    [Header("UI References")]
    public PlayerHealthUI healthUI;

    [Header("Ground")]
    public float groundY = -20f;
    public float groundWidth = 200f;
    public float groundDepth = 200f;

    private BoxWorld world;
    private PlayerController player;
    private InstancedBoxRenderer boxRenderer;
    private PowerupSystem powerups;
    private EnemySystem enemySystem;
    private ObstacleSystem obstacleSystem;
    private EndGoalSystem endGoalSystem;
    private CameraCullingSystem cameraCulling;

    void Start()
    {
        SetupCamera();

        Mesh mesh = CubeMeshBuilder.Build(width, height, depth);
        boxRenderer = new InstancedBoxRenderer(mesh, material);

        world = new BoxWorld(width, height, depth);

        Vector3 playerStart = new Vector3(0, 10, constantZPosition);
        world.CreatePlayer(playerStart);
        world.CreateGround(new Vector3(0, groundY, constantZPosition), groundWidth, groundDepth);
        world.SpawnRandomBoxes(instanceCount - 2, new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);

        player = new PlayerController(
            world, 
            cameraFollow, 
            playerStart, 
            movementSpeed, 
            gravity);
        
        enemySystem = new EnemySystem(
            world,
            player,
            groundY,
            constantZPosition
        );
        
        if (healthUI != null)
        {
            healthUI.UpdateHealth(
                enemySystem.CurrentHP,
                enemySystem.MaxHP
            );
        }

        powerups = new PowerupSystem(
            world,
            player,
            groundY,
            constantZPosition,
            enemySystem
        );
        
        obstacleSystem = new ObstacleSystem(
            world,
            groundY,
            constantZPosition
        );
        
        endGoalSystem = new EndGoalSystem(
            world,
            groundY,
            constantZPosition
        );
        
        cameraCulling = new CameraCullingSystem(
            cameraFollow.GetComponent<Camera>(),
            60f
        );
    }

    void Update()
    {
        if (player.IsDead || endGoalSystem.HasWon)
        {
            RenderWorld();;
            return;
        }

        player.Tick(Time.deltaTime);

        if (player.IsDead)
        {
            RenderWorld();
            return;
        }

        endGoalSystem.Tick();

        if (endGoalSystem.HasWon)
        {
            RenderWorld();
            return;
        }

        powerups.Tick(Time.deltaTime);

        enemySystem.Tick(
            Time.deltaTime,
            powerups.IsInvincible
        );
        
        if (healthUI != null)
        {
            healthUI.UpdateHealth(
                enemySystem.CurrentHP,
                enemySystem.MaxHP
            );
        }

        RenderWorld();
    }
    
    private void RenderWorld()
    {
        List<Matrix4x4> renderMatrices =
            cameraCulling.GetCulledMatrices(world.Matrices);

        boxRenderer.Render(renderMatrices);
    }

    private void SetupCamera()
    {
        if (cameraFollow != null) return;

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraFollow = mainCamera.GetComponent<PlayerCameraFollow>();
            if (cameraFollow == null)
            {
                cameraFollow = mainCamera.gameObject.AddComponent<PlayerCameraFollow>();
            }
        }
        else
        {
            // No camera in the scene yet — create one so the sample still runs.
            GameObject cameraObj = new GameObject("PlayerCamera");
            Camera cam = cameraObj.AddComponent<Camera>();
            cameraFollow = cameraObj.AddComponent<PlayerCameraFollow>();
            cam.tag = "MainCamera";
        }

        cameraFollow.offset = new Vector3(0, 0, -15);
        cameraFollow.smoothSpeed = 0.1f;
    }

    // Hook this up to a button to test spawning more boxes at runtime.
    public void AddRandomBox()
    {
        world.AddRandomBox(new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);
    }
}
