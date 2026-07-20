using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // 赋值你的SphereJupiter预制体
    public GameObject spherePrefab;
    // 5*5阵列
    private const int gridSize = 10;
    // 球体之间间隔距离，可自行调整
    public float gap = 4f;

    void Start()
    {
        // 双重循环生成XZ平面阵列
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 spawnPos = new Vector3(x * gap, 0, z * gap);
                GameObject sphere = Instantiate(spherePrefab, spawnPos, Quaternion.identity);
                sphere.name = $"Sphere_X{x}_Z{z}";
            }
        }
    }
}