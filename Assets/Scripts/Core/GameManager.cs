using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    private const float PLAYER_MIN_SIZE = 0.2f;
    private const float PLAYER_MAX_SIZE = 2f;

    private const float BULLET_MIN_SIZE = 0.01f;
    private const float BULLET_MAX_SIZE = 2f;

    [Header("Positions:")]
    [SerializeField] private Player player;
    [SerializeField] private Transform bulletSpawnPos;
    [SerializeField] private Transform levelEndDestination;

    [Space(10), Header("Components:")]
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private ScaleController scaleController;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private BulletController bulletController;
    [SerializeField] private PoolManager poolManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private MoveController moveController;

    [Space(10), Header("Game Settings:")]
    [SerializeField, Range(PLAYER_MIN_SIZE, PLAYER_MAX_SIZE)] private float playerStartSize;
    [SerializeField, Range(BULLET_MIN_SIZE, BULLET_MAX_SIZE)] private float startBulletSize;

    [SerializeField, Range(0.2f, 5f)] private float changeScaleSpeed;
    [SerializeField, Range(0f, 0.75f)] private float safetyPercent;
    [SerializeField, Range(0.1f, 5f)] private float minObstacleOffset;

    public static GameManager Instance { get; private set; }
    public GameStateMachine GameStateMachine { get; private set; } = new GameStateMachine();


    private void Awake()
    {
        Application.targetFrameRate = 60;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;


        levelGenerator.InitLevel(poolManager, (safetyPercent, PLAYER_MIN_SIZE, PLAYER_MAX_SIZE, minObstacleOffset, startBulletSize));

        player.transform.LookAt(levelEndDestination);
        player.Init(levelEndDestination);
        player.Inject(moveController);

        scaleController.Init(bulletController, changeScaleSpeed, playerStartSize, PLAYER_MIN_SIZE, PLAYER_MAX_SIZE);
        bulletController.Init(poolManager, scaleController, bulletSpawnPos, levelEndDestination, startBulletSize, BULLET_MAX_SIZE);
    }

    private void OnEnable()
    {
        inputManager.OnHold += scaleController.DecreaseEntityScales;

        inputManager.OnBeginTouch += bulletController.CreateBullet;
        inputManager.OnHold += bulletController.GrowBullet;
        inputManager.OnHoldEnd += bulletController.LaunchBullet;

        bulletController.OnBulletHit += player.CalculateSafeDistance;
    }

    private void OnDisable()
    {
        inputManager.OnHold -= scaleController.DecreaseEntityScales;

        inputManager.OnBeginTouch -= bulletController.CreateBullet;
        inputManager.OnHold -= bulletController.GrowBullet;
        inputManager.OnHoldEnd -= bulletController.LaunchBullet;

        bulletController.OnBulletHit -= player.CalculateSafeDistance;
    }

    public void RestartGame()
    {
        GameStateMachine.SetState(GameStateMachine.GameState.Menu);
        SceneManager.LoadScene(0);
    }
}
