using UnityEngine;

public class EndPoint : MonoBehaviour
{
    public GameManager gameManager; // 游戏管理
    private void Start()
    {
        // 获取当前关卡的游戏管理脚本
        GameObject.Find("Scene").TryGetComponent<GameManager>(out gameManager);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 玩家的标签Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // 被玩家触碰之后判断游戏是否结束
            if(gameManager != null && gameManager.IsGameOver())
            {
                GameManager.Level++;
                GameManager.GameOver = GameManager.Level > GameManager.MaxGameLevel;
                gameManager.LoadNextScene();
            }
        }
    }
}
