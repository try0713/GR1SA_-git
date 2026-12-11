using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("プレイヤーリスポーン")]
    [Tooltip("リスポーンポイント"), SerializeField]
    private Transform respawnPoint;

    // CharacterController
    private CharacterController characterController;

    // 初期化 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();

    }

    // 当たり判定処理
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn") == true)
        {
            // CharacterController がある状態で position の更新は出来ないので 
            // 一度コンポーネントを false にする 
            characterController.enabled = false;

            // inspector で設定した座標にワープ
            transform.position = respawnPoint.position;

            // CharacterController で移動しているので true に戻す
            characterController.enabled = true;

        }
    }



    // Update is called once per frame
    void Update()
    {
        

    }
}
