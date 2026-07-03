using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;   // UI管理器单例
    public GameWindow gameWindow;       // 游戏界面
    public MainWindow mainWindow;       // 游戏主界面
    public GameFailWindow gameFailWindow;       // 游戏失败界面
    public GameOverWindow gameOverWindow;       // 游戏通关界面
    private void Awake()
    {
        // 获取当前实例
        Instance = this;

        // 切换场景不销毁该节点
        DontDestroyOnLoad(this);

        LoadFirstScene();
        HideWindows();
    }
    // 加载游戏场景
    public void LoadFirstScene()
    {
        GameManager.GameOver = false;
        SceneManager.LoadScene("Level1");
    }
    // 启动游戏先隐藏不显示的窗口
    void HideWindows()
    {
        gameFailWindow?.gameObject.SetActive(false);
        gameOverWindow?.gameObject.SetActive(false);
    }
    // 回到主界面
    public void ShowMainWindow()
    {
        mainWindow?.ShowWindow();
    }
    // 打开游戏失败弹窗
    public void ShowGameFailWindow()
    {
        gameFailWindow?.ShowWindow();
    }
    // 打开游戏通关弹窗
    public void ShowGameOverWindow()
    {
        gameOverWindow?.ShowWindow();
    }
    // 更新当前关卡数
    public void UpdateLevel()
    {
        gameWindow?.UpdateLevel();
    }
}
