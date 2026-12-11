using Unity.VisualScripting;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [Header("星の自動生成")]
    [SerializeField] float interval = 2.0f;
    [SerializeField] GameObject starPrefab;

    [Header("乱数地点")]
    [SerializeField] Transform startSpawnPoint;
    [SerializeField] Transform endSpawnPoint;

    [Header("生成する親")]
    [SerializeField] Transform parent;


    float timer; //経過時間

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;
        if (timer > interval)
        {
            timer = 0.0f;
            Instantiate(starPrefab,
                       GetPoint(),
                      Quaternion.identity,
                      parent//生成する親を決定
                      );


        }

    }

    Vector3 GetPoint()
    {
        Vector3 sPos = startSpawnPoint.position;
        Vector3 ePos = endSpawnPoint.position;

        //sPosからePosのランダム位置を取得
        float x = Random.Range(sPos.x, ePos.x);
        float y = Random.Range(sPos.y, ePos.y);
        float z = Random.Range(sPos.z, ePos.z);

        return new Vector3(x,y,z);
    }
}
