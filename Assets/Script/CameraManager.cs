using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 相机管理脚本
/// </summary>
public class CameraManager : MonoBehaviour
{
    // 游戏使用16:9的分辨率进行开发
    private const float ScreenResolution = 16f / 9f;
    // 渲染场景的相机
    private Camera camera;

    // 相机Fov的初始值
    public int Fov = 50;
    private void Awake()
    {
        // 该脚本挂载在Camera下，通过此方法获取当前使用的相机
        camera = GetComponent<Camera>();

        AdjustCameraResolution();
    }
    /// <summary>
    /// 根据屏幕分辨率调整相机的FOV，保证游戏完整的在屏幕上渲染
    /// </summary>
    void AdjustCameraResolution()
    {
        // 根据当前屏幕分辨率，等比缩放
        var resolution = (float)Screen.width / Screen.height;
        var fov = ScreenResolution / resolution * Fov;
        camera.fieldOfView = fov;

        Debug.Log("当前相机的FOV为" + camera.fieldOfView);
    }
}
