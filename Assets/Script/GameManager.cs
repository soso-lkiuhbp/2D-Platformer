using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static readonly int MaxGameLevel = 3;   // 最大关卡数
    public List<GameObject> Fruits = new List<GameObject>();    // 当前关卡所有的水果
    public PlayerController playerController;   // 角色控制脚本
    public static int Level = 1;    // 当前关卡
    public static bool GameOver = false;        // 已通关
    // 判断当前游戏是否结束
    public bool IsGameOver()
    {
        // 遍历所有的果子 是否还有果子未收集
        foreach(var fruit in Fruits)
        {
            if (fruit.activeSelf)
            {
                return false;
            }
        }

        return true;
    }
    // 重置游戏场景
    public void ResetGame()
    {
        // 复原所有的果子
        foreach (var fruit in Fruits)
        {
            fruit.SetActive(true);
        }
        // 复原角色位置
        playerController?.ResetPosition();
    }
    // 加载下一个关卡场景
    public void LoadNextScene()
    {
        // 游戏已通关
        if(Level > MaxGameLevel)
        {
            // 回到第一关
            UIManager.Instance?.ShowGameOverWindow();
        }
        else if (Level > 0 && Level <= MaxGameLevel)
        {
            // 加载下一个关卡场景
            SceneManager.LoadScene($"Level{Level}");
        }

        // 更新关卡数
        UIManager.Instance?.UpdateLevel();
    }
}
