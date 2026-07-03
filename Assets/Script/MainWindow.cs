using UnityEngine;
using UnityEngine.UI;

public class MainWindow : MonoBehaviour
{
    private void Awake()
    {
        // 给开始游戏按钮绑带点击事件
        transform.Find("StartGameBtn").GetComponent<Button>().onClick.AddListener(StartGame);
        // 给退出游戏按钮绑带点击事件
        transform.Find("QuitGameBtn").GetComponent<Button>().onClick.AddListener(QuitGame);
    }
    // 开始游戏 隐藏该界面
    void StartGame()
    {
        gameObject.SetActive(false);

        // 重置游戏当前关卡
        if (GameObject.Find("Scene").TryGetComponent<GameManager>(out var gameManager))
        {
            gameManager.ResetGame();
        }
    }
    // 退出游戏
    void QuitGame()
    {
        Application.Quit();
    }
    // 回到主界面
    public void ShowWindow()
    {
        gameObject.SetActive(true);
    }
}
