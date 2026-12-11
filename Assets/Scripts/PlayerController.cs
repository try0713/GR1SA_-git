using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("プレイヤー操作")]
    [Tooltip("入力"), SerializeField]
    private InputActionReference moveActionRef;
    [Tooltip("ジャンプ入力"), SerializeField]
    private InputActionReference jumpActionRef;
    [Tooltip("移動速度"), Range(0.0f, 15.0f), SerializeField]
    private float moveSpeed = 5.0f;
    [Tooltip("ジャンプ力"), SerializeField]
    private float jumpPower = 5.0f;
    [Tooltip("回転速度"), SerializeField, Range(0.0f, 0.3f)]
    private float rotationSmoothTime = 0.12f;

    [Header("重力")]
    [Tooltip("常にかけ続ける最小重力"), SerializeField]
    private float minGravity = 2.0f;
    [Tooltip("重力最大値"), SerializeField]
    private float maxGravity = 10.0f;

    // 移動
    private float rotationVelocity= 0.0f; // 現在回転速度 
    private float targetRotation= 0.0f;   // 入力から得た角度
    private float currentSpeeed = 0.0f;   // 移動速度

    // 重力 
    private float gravity = 0.0f;

    // 入力 
    private Vector2 input;


    // コンポーネント 
    private CharacterController characterController;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // 「移動」アクションの入力値を取得 
        input = moveActionRef.action.ReadValue<Vector2>();

        
       
        Gravity();
        Jump();
        Move();
        Rotate();  //回転
        SetAnimation(); // アニメーション設定 
    }

    // 移動 
    private void Move()
    {
        //float speed = moveSpeed * Time.deltaTime;
        ////Vector3 motion = speed * new Vector3(input.x, 0.0f, input.y);
        //speed = speed * input.magnitude;
        //Vector3 vertical = new Vector3(0.0f, gravity, 0.0f) * Time.deltaTime;

        // 現在の移動量を設定
        currentSpeeed = moveSpeed * input.magnitude;

        // キャラの移動
        float speed =currentSpeeed* Time.deltaTime;
        Vector3 vertical = new Vector3(0.0f, gravity, 0.0f) * Time.deltaTime;

        // 移動軸
        Vector3 axis = Quaternion.Euler(0.0f, targetRotation, 0.0f) * Vector3.forward;

        // 移動 
        characterController.Move(axis * speed + vertical);
    }

    // ジャンプ
    private void Jump()
    {
        // プレイヤーが地面に付いているか 
        bool isGrounded = characterController.isGrounded;
        // ジャンプボタンを入力したか 
        bool inputJump = jumpActionRef.action.WasPressedThisFrame();
        // 両方が true の場合、上方向に加速度を付ける 
        if (isGrounded && inputJump)
        {
            gravity = jumpPower;
        }
    }

    // 重力 
    private void Gravity()
    {
        // 地面に接していないは重力発生 
        if (!characterController.isGrounded)
        {
            // Physics.gravity.y は Edit->ProjectSettings->Physics->Settings->Gravityの
            //値を参照
            gravity += Physics.gravity.y * Time.deltaTime;

            // 重力最大値以上にならないように修正する。 
            if (gravity < -maxGravity)
            {
                gravity = -maxGravity;
            }
        }
        else
        {
            // 少し下方向に力を加える事で、地面判定をより強固な物にする 
            gravity = -minGravity;
        }
    }

    // 回転
    private void Rotate()
    {
        //入力値があれば回転を行う 
        if(input.magnitude!=0.0f)
        {
            // スティック入力(x,y)から向いている方向をラジアンで求め、度に変換 
            // (-1～1) -> (-180～180)
            float inputRotate = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;

            // 現在の回転値に入力回転を代入
            targetRotation = inputRotate + Camera.main.transform.eulerAngles.y;

            // 入力方向へ滑らか(スムーズ)に回転を行う
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y,
                targetRotation, ref rotationVelocity, rotationSmoothTime);

            // プレイヤーを回転させる
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);



        }



    }

    private void SetAnimation()
    {
        // 移動速度によってアニメーションを変更
        animator.SetFloat("Speed", currentSpeeed / moveSpeed);

        // 地面判定はCharacterControllerコンポーネントが持っている 
        animator.SetBool("Ground",characterController.isGrounded);


    }


}