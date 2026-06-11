using UnityEngine;
using System.Collections.Generic;

public class GroundManager : MonoBehaviour
{
    [Header("--- 參照設定 ---")]
    public GameObject groundPrefab;   // 放剛剛製作的 Ground 預製物件
    public Transform playerTransform; // 放動物角色

    [Header("--- 跑道參數 ---")]
    public float groundLength = 100f; // ⚠️一塊跑道的長度 (如果是 Plane 縮放 Z 軸設 10，預設長度就是 100)
    public int maxGroundSegments = 3; // 畫面上同時存在的跑道數量

    // 用來記錄目前畫面上所有跑道的清單
    private List<GameObject> activeGrounds = new List<GameObject>();
    private float nextSpawnZ = 0f;    // 下一塊跑道要放置的 Z 軸坐標

    void Start()
    {
        // 遊戲剛開始時，先連續生成 3 塊跑道串接在一起
        for (int i = 0; i < maxGroundSegments; i++)
        {
            SpawnGround();
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // 核心邏輯：當動物的 Z 軸位置，超越了「最老的那塊跑道的末端」時
        // 就把最老的那塊移到最前面
        if (playerTransform.position.z > (activeGrounds[0].transform.position.z + groundLength))
        {
            MoveGroundToFront();
        }
    }

    // 在前方生成一塊新跑道
    void SpawnGround()
    {
        Vector3 spawnPos = new Vector3(0f, 0f, nextSpawnZ);
        GameObject go = Instantiate(groundPrefab, spawnPos, Quaternion.identity);
        
        activeGrounds.Add(go);
        nextSpawnZ += groundLength; // 累加 Z 軸，讓下一塊再往前接
    }

    // 把最後面（動物已經走過）的跑道，移到最前面循環利用
    void MoveGroundToFront()
    {
        // 1. 取出清單中第 0 個（最舊的）跑道
        GameObject oldestGround = activeGrounds[0];
        activeGrounds.RemoveAt(0);

        // 2. 將它的位置移動到目前的最前端
        oldestGround.transform.position = new Vector3(0f, 0f, nextSpawnZ);

        // 3. 重新塞回清單的最後面，並更新下一次要拼接的座標
        activeGrounds.Add(oldestGround);
        nextSpawnZ += groundLength;
    }
}
