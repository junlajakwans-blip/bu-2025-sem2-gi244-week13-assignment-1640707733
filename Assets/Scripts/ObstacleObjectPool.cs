using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;

    [Header("Settings")]
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        // เริ่มต้น List
        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();

        // สร้างวัตถุเตรียมไว้ (Pre-fill)
        GeneratePool(obstacleBarrelPool, obstacleBarrelPrefab);
        GeneratePool(obstacleBarrierPool, obstacleBarrierPrefab);
        GeneratePool(obstacleStoneWallPool, obstacleStoneWallPrefab);
    }

    private void GeneratePool(List<GameObject> pool, GameObject prefab)
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewObjectInPool(pool, prefab);
        }
    }

    private GameObject CreateNewObjectInPool(List<GameObject> pool, GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, transform); // เก็บไว้ใต้ Pool Transform เพื่อความเรียบร้อย
        obj.SetActive(false);
        pool.Add(obj);
        return obj;
    }

    public GameObject Acquire(int obstacleType)
    {
        List<GameObject> targetPool = GetPoolByType(obstacleType);
        GameObject prefab = GetPrefabByType(obstacleType);

        if (targetPool == null || prefab == null) return null;

        // ค้นหา Object ที่ไม่ได้ถูกใช้งาน (Inactive)
        foreach (GameObject obj in targetPool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        // ถ้าวนหาแล้วไม่เจอ (Pool เต็ม) ให้สร้างใหม่เพิ่ม (Auto-expand)
        GameObject newObj = CreateNewObjectInPool(targetPool, prefab);
        newObj.SetActive(true);
        return newObj;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        // การคืนค่าใน System นี้เพียงแค่ปิดการใช้งาน (Deactivate)
        // วัตถุจะยังอยู่ใน List เดิมเพื่อรอการเรียกใช้ใหม่ใน Acquire
        if (obstacle != null)
        {
            obstacle.SetActive(false);
        }
    }

    // Helper: จับคู่ int ID กับ List ที่ถูกต้อง
    private List<GameObject> GetPoolByType(int type)
    {
        return type switch
        {
            0 => obstacleBarrelPool,
            1 => obstacleBarrierPool,
            2 => obstacleStoneWallPool,
            _ => null
        };
    }

    // Helper: จับคู่ int ID กับ Prefab ที่ถูกต้อง
    private GameObject GetPrefabByType(int type)
    {
        return type switch
        {
            0 => obstacleBarrelPrefab,
            1 => obstacleBarrierPrefab,
            2 => obstacleStoneWallPrefab,
            _ => null
        };
    }
}