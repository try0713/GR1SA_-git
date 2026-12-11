using System.Data;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("動き")]
    [Tooltip("跳ねる量"),SerializeField]
    private float bobbingAmount = 0.1f;
    [Tooltip("跳ねる速度"), SerializeField]
    private float bobbingSpeed = 1f;
    [Tooltip("回転速度"),SerializeField]
    private float rotationSpeed = 100f;
    [SerializeField]
    private GameObject getEffectPrefab;

    private Vector3 startPosition;
    private float timer;

    void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        //前方向の軸に沿って回転する
        transform.Rotate(transform.forward, rotationSpeed*Time.deltaTime);

        //上下移動をする。Sinカーブに沿って移動 
        timer += Time.deltaTime * bobbingSpeed;
        float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        transform.position=new Vector3(
            transform.position.x, newY,
            transform.position.z);

    }

    // 触れた時に呼ばれる当たり判定 
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            // 取得数を加算
            StarCounter.Instance.GetStar();
            //エフェクトの生成
            Instantiate(getEffectPrefab,transform.position,Quaternion.identity);

            //自分自身を消す
            Destroy(gameObject);
        }


    }


}
