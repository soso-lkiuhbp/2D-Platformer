using UnityEngine;
using UnityEngine.UI;

public class GameFailWindow : MonoBehaviour
{
    private void Awake()
    {
        // 给重新游戏按钮绑带点击事件
        transform.Find("RePlayBtn").GetComponent<Button>().onClick.AddListener(RePlayGame);
        // 给回到主界面按钮绑带点击事件
        transform.Find("BackMainBtn").GetComponent<Button>().onClick.AddListener(BackToMain);
    }
    // 重新游戏
    void RePlayGame()
    {
        gameObject.SetActive(false);

        // 重置游戏当前关卡
        if(GameObject.Find("Scene").TryGetComponent<GameManager>(out var gameManager))
        {
            gameManager.ResetGame();
        }
    }
    // 回到主界面
    void BackToMain()
    {
        gameObject.SetActive(false);
        UIManager.Instance?.ShowMainWindow();
    }
    // 打开游戏失败弹窗
    public void ShowWindow()
    {
        gameObject.SetActive(true);
    }
}
