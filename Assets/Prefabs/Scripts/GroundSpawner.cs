using UnityEngine;
public class GroundSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] normalGrounds;
    [SerializeField] private GameObject[] obstacleGrounds;
    [Header("Spawn Settings")]
    [SerializeField] private Transform platformSpawnPoint;
    [SerializeField] private Transform obstacleSpawnPoint;
    [SerializeField] private float spawnRate = 2f;
    [Header("Obstacle Chance")]
    [Range(0, 100)]
    [SerializeField] private int obstacleChance = 30;
    [Header("Gold")]
    [SerializeField] private GameObject goldPrefab;
    [Header("Spawn Chance")]
    [Range(0, 100)]
    [SerializeField] private int goldChance = 40;
    [Header("Spawn Gold Area")]
    [SerializeField] private float minY = -1f;
    [SerializeField] private float maxY = 3f;
    [SerializeField] private Transform spawnXPoint;
    [Header("Spawn Timing")]
    [SerializeField] private float spawnGoldRate = 2f;
    [Header("Others")]
    [SerializeField] private GameObject firstGround;
    [SerializeField] private GameObject firstCoin;
    void SpawnGround()
    {
        int randomChance = Random.Range(0, 100);

        GameObject selectedPrefab;
        int randomGround = Random.Range(0, normalGrounds.Length);
        selectedPrefab = normalGrounds[randomGround];
        Instantiate(selectedPrefab, platformSpawnPoint.position, Quaternion.identity);
        if (randomChance < obstacleChance)
        {
            int randomObstacle = Random.Range(0, obstacleGrounds.Length);
            selectedPrefab = obstacleGrounds[randomObstacle];
            Instantiate(selectedPrefab, obstacleSpawnPoint.position, Quaternion.identity);
        }     
    }
    void SpawnGold()
    {
        int randomChance = Random.Range(0, 100);
        if (randomChance > goldChance) return;
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(spawnXPoint.position.x, randomY, 0f);
        Instantiate(goldPrefab, spawnPos, Quaternion.identity);
    }
    void FirstGround()
    {
        firstGround.GetComponent<GroundMover>().moveSpeed = 5f;
        firstCoin.GetComponent<GroundMover>().moveSpeed = 5f;
    }
    private void OnEnable()
    {
        MenuButtons.StartGame += PlayerController_StartPlayer;
    }
    private void PlayerController_StartPlayer()
    {
        InvokeRepeating(nameof(SpawnGround), 2f, spawnRate);
        InvokeRepeating(nameof(SpawnGold), 2f, spawnGoldRate);
        Invoke(nameof(FirstGround), 2f);
    }
    private void OnDisable()
    {
        MenuButtons.StartGame -= PlayerController_StartPlayer;
    }
}