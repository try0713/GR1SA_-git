using TMPro;
using UnityEngine;

public class StarCounter : MonoBehaviour
{
    public static StarCounter Instance => instance;
    private static StarCounter instance;

    [Header("星取得数")]
    [Tooltip("取得必要数"), SerializeField]
    private int needCount = 10;

    //コンポーネント
    [Tooltip("星取得数テキスト"), SerializeField]
    private TextMeshProUGUI starText;

    //現在の星必要数
    private int count;

    //星を取得
    public void GetStar()
    {
        count--;

        Debug.Log("残りコイン必要数：" + count);
    }

    //初期化(Start関数より先に呼ばれる) 
    private void Awake()
    {
        // シングルトンは二つあるとどちらを参照すればいいか分からなくなるので、 
        // 二回呼ばれた時に二回目以降のオブジェクトは破棄する
        if(instance != null&&instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //必要数を代入
        count = needCount;
    }

    // Update is called once per frame
    void Update()
    {
        //文字更新
        starText.text = count.ToString()+" / 10";
    }
}
