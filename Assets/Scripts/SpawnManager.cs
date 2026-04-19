using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public ObstacleObjectPool pool; // ลาก Script Pool มาใส่ใน Inspector
    private PlayerController playerControllerScript;

    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating(nameof(Spawn), 2f, 2f);
    }

    void Spawn()
    {
        if (playerControllerScript.gameOver) return;

        // สุ่มเลข 0, 1, 2 ตามโจทย์
        int randomType = Random.Range(0, 3);
        
        GameObject obstacle = pool.Acquire(randomType);
        if (obstacle != null)
        {
            obstacle.transform.position = spawnPoint.position;
            obstacle.transform.rotation = obstacle.transform.rotation;
            
            // ส่งข้อมูลไปให้ Script ที่ควบคุมการเคลื่อนที่ ว่าเมื่อไหร่ควรเรียก pool.Release
            // หรือจะใช้ Invoke เพื่อคืนค่าตามเวลาก็ได้ครับ
            StartCoroutine(ReleaseAfterTime(obstacle, randomType, 5f));
        }
    }

    // ตัวอย่างการ Release เมื่อผ่านไป 5 วินาที (หรือเมื่อตกขอบจอ)
    System.Collections.IEnumerator ReleaseAfterTime(GameObject obj, int type, float delay)
    {
        yield return new WaitForSeconds(delay);
        pool.Release(obj, type);
    }
}