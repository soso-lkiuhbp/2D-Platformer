using UnityEngine;

// 角色状态
public enum PlayerState
{
    Idle,   // 待机
    Run,    // 跑
    Jump,   // 跳
    DoubleJump, // 双跳
    Hit,        // 受伤
}
public class PlayerController : MonoBehaviour
{
    public float Speed = 10f;               // 角色移动速度
    public float jumpForce = 10f;         // 跳跃力的大小
    public bool isGrounded = false;       // 角色是否在地面上
    private Rigidbody2D rb;               // 刚体组件
    private Transform body;             // 角色
    private PlayerState state;              // 角色状态
    private Animator animator;              // 角色动画控制器
    private Vector3 startPosition;              // 角色起始位置
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // 获取角色的刚体组件
        animator = GetComponent<Animator>(); // 获取角色的动画控制器
        body = transform.Find("body"); // 获取角色
        startPosition = transform.position; // 获取角色位置
    }
    void Update()
    {
        if(state == PlayerState.Hit || GameManager.GameOver)
        {
            return;
        }

        // 获取水平轴的值,如果玩家向左移动键盘或游戏手柄，该值将为负；如果玩家向右移动，该值将为正
        var axisY = Input.GetAxis("Horizontal");
        if(axisY != 0)
        {
            // 移动角色
            float translation = axisY * Speed;
            transform.Translate(translation * Time.deltaTime, 0, 0);

            int direction = axisY > 0 ? 0 : 180;
            // 获取当前的欧拉角（Euler Angles）
            Vector3 currentEulerAngles = body.eulerAngles;
            // 获取当前的欧拉角（Euler Angles）
            currentEulerAngles.y = direction;
            // 使用新的欧拉角设置旋转
            body.eulerAngles = currentEulerAngles;

            SetPlayerState(InJumnp() ? state : PlayerState.Run);
        }
        else
        {
            SetPlayerState(InJumnp() ? state : PlayerState.Idle);
        }
        // 检查空格键是否被按下  
        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || state == PlayerState.Jump))
        {
            // 应用跳跃力  
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false; // 跳跃后设置角色不在地面上
            SetPlayerState(state == PlayerState.Jump ? PlayerState.DoubleJump : PlayerState.Jump);
        }
    }
    // 这个方法可以用来检测角色是否触发了地面  
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state == PlayerState.Hit || GameManager.GameOver)
        {
            return;
        }
        // 地面的标签Ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true; // 角色接触地面时设置为在地面上

            SetPlayerState(PlayerState.Idle);
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        // 地面的标签Ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false; // 角色离开地面时设置为不在地面上  
        }
    }
    // 设置角色当前的状态 并播放动画
    private void SetPlayerState(PlayerState playerState)
    {
        // 状态是否改变
        var hasChange = state != playerState;
        state = playerState;
        // 需要切换状态
        if (hasChange)
        {
            switch (playerState)
            {
                // 进入待机
                case PlayerState.Idle:
                    animator.Play("Idle", 0, 0);
                    break;
                // 进入跑
                case PlayerState.Run:
                    animator.Play("Run", 0, 0);
                    break;
                // 进行跳动
                case PlayerState.Jump:
                    animator.Play("Jump", 0, 0);
                    break;
                // 进入双跳
                case PlayerState.DoubleJump:
                    animator.Play("DoubleJump", 0, 0);
                    break;
                // 受到伤害
                case PlayerState.Hit:
                    animator.Play("Hit", 0, 0);
                    break;
            }
        }
    }
    // 判断当前是否在跳的状态中
    private bool InJumnp()
    {
        return state == PlayerState.Jump || state == PlayerState.DoubleJump;
    }
    // 受到伤害
    public void OnHit()
    {
        SetPlayerState(PlayerState.Hit);
        // 延迟0.3秒 播放完动画再打开失败界面
        UIManager.Instance?.Invoke("ShowGameFailWindow", 0.3f);
    }
    // 复原位置
    public void ResetPosition()
    {
        transform.position = startPosition;
        SetPlayerState(PlayerState.Idle);
    }
}
