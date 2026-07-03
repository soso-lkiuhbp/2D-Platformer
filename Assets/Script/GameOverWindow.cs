using UnityEngine;
using UnityEngine.UI;

public class GameOverWindow : MonoBehaviour
{
    private void Awake()
    {
        // 给重新游戏按钮绑带点击事件
        transform.Find("RePlayBtn").GetComponent<Button>().onClick.AddListener(RePlayGame);
        // 给回到主界面按钮绑带点击事件
        transform.Find("QuitGameBtn").GetComponent<Button>().onClick.AddListener(QuitGame);
    }
    // 重新游戏
    void RePlayGame()
    {
        gameObject.SetActive(false);

        // 回到第一关
        GameManager.GameOver = false;
        GameManager.Level = 1;
        UIManager.Instance?.LoadFirstScene();
        UIManager.Instance?.ShowMainWindow();

        // 更新关卡数
        UIManager.Instance?.UpdateLevel();
    }
    // 退出游戏
    void QuitGame()
    {
        Application.Quit();
    }
    // 打开游戏通关弹窗
    public void ShowWindow()
    {
        gameObject.SetActive(true);
    }
}
