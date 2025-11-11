using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    private const int OBSTACLES_AT_ROW = 6;
    [SerializeField] private Transform spawnStartPoint;
    [SerializeField] private Transform spawnEndPoint;
    [SerializeField] private Transform spawnPoint;

    private PoolManager poolManager;

    private float safetyPercent;
    private float levelLenght;
    private float obstacleSpacing;
    private float minPlayerSize;
    private float maxPlayerSize;
    private float minBulletSize;

    public void InitLevel(PoolManager poolManager, (float safetyPercent, float minPlayerSize, float maxPlayerSize, float obstacleSpacing, float minBulletSize) levelSettings)
    {
        this.poolManager = poolManager;

        safetyPercent = levelSettings.safetyPercent;

        minPlayerSize = levelSettings.minPlayerSize;
        maxPlayerSize = levelSettings.maxPlayerSize;
        obstacleSpacing = levelSettings.obstacleSpacing;
        minBulletSize = levelSettings.minBulletSize;

        CalculateObstaclesCount();
    }

    private void CalculateObstaclesCount()
    {
        float playerTotalCapacity = (maxPlayerSize - minPlayerSize) * (1f - safetyPercent);
        int obstaclesCount = Mathf.FloorToInt(playerTotalCapacity / minBulletSize);
        GenerateLevel(obstaclesCount);
    }

    private void GenerateLevel(int obstaclesCount)
    {
        Debug.Log(obstaclesCount);
        poolManager.CreateObstaclePool(obstaclesCount * OBSTACLES_AT_ROW); //two sides from center Left and Right

        levelLenght = Vector3.Distance(spawnStartPoint.position, spawnEndPoint.position);
        float offsetBetweeRows = levelLenght / obstaclesCount;

        spawnPoint.transform.position = spawnStartPoint.position;
        spawnPoint.transform.LookAt(spawnEndPoint);

        for (int i = 0; i < obstaclesCount; i++)
        {
            spawnPoint.position = Vector3.MoveTowards(spawnPoint.position, spawnEndPoint.position, Random.Range(obstacleSpacing, offsetBetweeRows));

            Vector3 pos = spawnPoint.transform.position;
            pos.x += Random.Range(-obstacleSpacing, obstacleSpacing);
            pos.z += Random.Range(-obstacleSpacing, obstacleSpacing);

            poolManager.GetObject<Obstacle>().transform.position = pos;

            for (int k = 0; k < OBSTACLES_AT_ROW; k++)
            {
                float randomOffset = Random.Range(-obstacleSpacing, obstacleSpacing);
                Vector3 addtionalPos = spawnPoint.transform.position;

                if (k % 2 == 0) addtionalPos -= new Vector3(k * randomOffset, 0f, k * randomOffset);
                else addtionalPos += new Vector3(k * randomOffset, 0f, k * randomOffset);
                poolManager.GetObject<Obstacle>().transform.position = addtionalPos;
            }
        }
    }
}
