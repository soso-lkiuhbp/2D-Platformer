using UnityEngine;
using UnityEngine.UI;

public class GameWindow : MonoBehaviour
{
    private Text levelText;             // 关卡显示文本
    private void Awake()
    {
        // 获取关卡数组件
        levelText = transform.Find("LevelText").GetComponent<Text>();

        UpdateLevel();
    }
    // 更新当前关卡数
    public void UpdateLevel()
    {
        levelText.text = $"关卡{GameManager.Level}";
    }
}
