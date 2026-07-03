# 2D 横版跳跃闯关游戏

基于 Unity 2021.3.15f1c1 开发的 2D 横版跳跃闯关游戏。玩家操控角色在平台间移动跳跃，收集全部水果后到达终点通关，共 3 关完整流程。

## 演示视频

[点击观看游戏演示](https://b23.tv/MSsNs1I)

---

## 技术栈

| 项目 | 说明 |
|------|------|
| 引擎版本 | Unity 2021.3.15f1c1 |
| 编程语言 | C# |
| 渲染管线 | Built-in（2D） |
| 核心模块 | 2D Physics、Animator 状态机、TextMeshPro、uGUI |
| 开发分辨率 | 16:9 |

---

## 操作方式

| 按键 | 功能 |
|------|------|
| A / D 或 ← / → | 左右移动 |
| Space | 跳跃（地面跳跃 + 空中二段跳） |

---

## 核心系统

### 1. 角色控制器（PlayerController）

- 基于 `Rigidbody2D` 的 2D 物理移动，速度可配置（`Speed`、`jumpForce`）
- **枚举状态机驱动动画**（`PlayerState`）：Idle / Run / Jump / DoubleJump / Hit，状态切换时调用 `Animator.Play()` 播放对应动画
- **二段跳实现**：地面时按空格触发第一段跳跃（Jump），跳跃状态中再按空格触发二段跳（DoubleJump），二段跳状态下无法继续跳跃
- **方向翻转**：根据水平输入轴向设置角色 body 的欧拉角 Y 分量（0° 朝右 / 180° 朝左）
- **地面检测**：`OnCollisionEnter2D` + `CompareTag("Ground")`，接触地面时恢复 `isGrounded` 并切换到 Idle 状态
- **受伤反馈**：碰到障碍物后进入 Hit 状态，延迟 0.3 秒（`Invoke`）弹出失败界面
- **位置复原**：`ResetPosition()` 记录初始位置，重试时复原

### 2. 关卡管理（GameManager）

- 共 3 关（`MaxGameLevel = 3`），场景命名 `Level1` ~ `Level3`
- **通关条件**：`IsGameOver()` 遍历当前关卡所有水果（`Fruits` 列表），全部 `SetActive(false)` 即全部收集完毕
- **关卡推进**：终点检测到玩家且所有水果已收集 → `Level++` → `LoadNextScene()` 加载下一关；超出最大关卡数时显示通关界面
- **场景重置**：`ResetGame()` 重新激活所有水果 + 复原角色位置

### 3. 终点逻辑（EndPoint）

- 玩家触碰终点时，先调用 `gameManager.IsGameOver()` 检查是否已收集全部水果
- **未集齐水果时到达终点不会通关**，必须收集完所有水果才能进入下一关
- 通关后 `Level++`，若 `Level > MaxGameLevel` 则标记 `GameOver = true` 并显示通关界面

### 4. 相机适配（CameraManager）

- 以 16:9 为基准分辨率开发
- `AdjustCameraResolution()`：根据当前屏幕宽高比等比缩放相机 FOV，保证不同分辨率下画面完整渲染
- 在 `Awake` 阶段自动执行适配

### 5. UI 管理系统（UIManager）

- **单例模式**（`Instance`），配合 `DontDestroyOnLoad` 跨场景持久化
- 统一管理 4 类窗口：

| 窗口脚本 | 功能 |
|----------|------|
| `MainWindow` | 主菜单（开始游戏 / 退出） |
| `GameWindow` | 游戏内 HUD（关卡数显示） |
| `GameFailWindow` | 失败弹窗（重试 / 回到主菜单） |
| `GameOverWindow` | 通关弹窗（重新游戏 / 退出） |

### 6. 游戏元素

| 脚本 | 标签 | 功能 |
|------|------|------|
| `Fruit.cs` | — | 收集物，玩家触碰后 `SetActive(false)` 隐藏 |
| `Gear.cs` | — | 障碍物（齿轮），触碰玩家后调用 `PlayerController.OnHit()` |
| `EndPoint.cs` | — | 终点，触碰后检查是否集齐水果，满足条件则推进关卡 |

---

## 游戏流程

```
主菜单（MainWindow）
  │
  ▼ 开始游戏
Level 1 ──→ 收集所有水果 ──→ 到达终点 ──→ Level 2 ──→ ... ──→ Level 3 ──→ 通关界面
  │                                                                        │
  │ 碰到齿轮障碍                                                            │ 重新游戏
  ▼                                                                        ▼
失败界面 ←────────────────────────────────────────────────────── 重置回 Level 1
  │
  ├─ 重试：重置当前关卡（复原水果 + 角色位置）
  └─ 回到主菜单
```

---

## 文件结构

```
Assets/
├── Script/
│   ├── PlayerController.cs    # 角色控制器（状态机 + 二段跳 + 受伤）
│   ├── GameManager.cs         # 关卡管理（通关判断 + 场景加载 + 重置）
│   ├── EndPoint.cs            # 终点（集齐水果后推进关卡）
│   ├── CameraManager.cs       # 相机适配（动态 FOV）
│   ├── UIManager.cs           # UI 管理器（单例 + 跨场景持久化）
│   ├── MainWindow.cs          # 主菜单窗口
│   ├── GameWindow.cs          # 游戏内 HUD（关卡显示）
│   ├── GameOverWindow.cs      # 通关弹窗
│   ├── GameFailWindow.cs      # 失败弹窗
│   ├── Fruit.cs               # 收集物
│   ├── Gear.cs                # 障碍物
│   └── PlayerState.cs         # 角色状态枚举（定义在 PlayerController.cs 中）
├── Scenes/
│   ├── Main.unity             # 主场景（UI + 初始化）
│   ├── Level1.unity           # 第 1 关
│   ├── Level2.unity           # 第 2 关
│   └── Level3.unity           # 第 3 关
├── Resources/
│   ├── Prefabs/
│   │   ├── Characters/        # 角色预制体
│   │   ├── Fruits/            # 水果预制体
│   │   ├── Gears/             # 齿轮障碍物预制体
│   │   ├── Pendulum/          # 摆锤障碍物预制体
│   │   └── Points/            # 积分点预制体
│   ├── Res/
│   │   ├── Icon.jpg           # 游戏图标
│   │   ├── Scene/             # 场景资源
│   │   └── UI/                # UI 资源
│   └── 像素积木体.ttf          # 像素风字体
└── ...
```

---

## 运行方式

1. 安装 Unity 2021.3.15f1c1（通过 Unity Hub）
2. 打开项目文件夹 `FruitNinja`
3. 等待 Unity 导入资源并编译脚本
4. 打开 `Assets/Scenes/Main.unity` 场景
5. 点击 Play 运行

---

## 作者

**陈丽思** · [GitHub](https://github.com/soso-lkiuhbp) · [作品集](https://soso-lkiuhbp.github.io)
