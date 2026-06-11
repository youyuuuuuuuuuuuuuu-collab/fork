using UnityEngine;

public class Obstawner : MonoBehaviour
{
    [Header("--- 參照設定 ---")]
    public GameObject obstaclePrefab; // 放剛剛製作的 Obstacle 預製物件
    public Transform playerTransform; // 放動物角色，用來計算生成距離

    [Header("--- 生成參數 ---")]
    public float spawnInterval = 2f;  // 每隔幾秒生成一個障礙物
    public float spawnDistanceAhead = 30f; // 在動物前方多遠的地方生成
    public float laneDistance = 3.0f; // 跑道距離（要跟動物腳本一致）

    private float timer = 0f;
    // 跑道的 X 軸位置陣列：-3 (左), 0 (中), 3 (右)
    private float[] lanes = new float[3];

    void Start()
    {
        // 初始化三條線道的 X 軸座標
        lanes[0] = -laneDistance; // 左
        lanes[1] = 0f;            // 中
        lanes[2] = laneDistance;  // 右
    }

    void Update()
    {
        if (playerTransform == null) return;

        // 計時器
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f; // 重設計時器
        }
    }

    void SpawnObstacle()
    {
        // 1. 隨機選一條跑道 (0, 1, 2)
        int randomLane = Random.Range(0, 3);
        float spawnX = lanes[randomLane];

        // 2. 計算生成的 Z 軸位置（動物當前位置 + 前方固定距離）
        float spawnZ = playerTransform.position.z + spawnDistanceAhead;

        // 3. 設定生成的位置 (高度固定在 1)
        Vector3 spawnPosition = new Vector3(spawnX, 1f, spawnZ);

        // 4. 複製障礙物到場景中
        GameObject newObstacle = Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);

        // 5. 【優化】10秒後自動銷毀該障礙物，避免地圖上堆積太多垃圾導致遊戲卡頓
        Destroy(newObstacle, 10f);
    }
}