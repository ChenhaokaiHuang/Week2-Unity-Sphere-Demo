using UnityEngine;

public class SphereBehavior : MonoBehaviour
{
    // XZ平面随机移动范围，可在Inspector面板调整
    public float moveRange = 2.5f;
    private float logTimer;
    private float moveTimer;

    void Update()
    {
        // 累加计时
        logTimer += Time.deltaTime;
        moveTimer += Time.deltaTime;

        // 需求4：每0.5秒打印球体名称与坐标
        if (logTimer >= 0.5f)
        {
            logTimer = 0;
            Vector3 pos = transform.position;
            Debug.Log($"球体名称：{gameObject.name}，X={pos.x:F2} Z={pos.z:F2}");
        }

        // 需求3：每1秒随机修改XZ坐标
        if (moveTimer >= 1f)
        {
            moveTimer = 0;
            float randX = Random.Range(-moveRange, moveRange);
            float randZ = Random.Range(-moveRange, moveRange);
            transform.position += new Vector3(randX, 0, 0);
        }
    }
}