# 2D Flappy Bird 小游戏设计说明文档

![alt text](image.png)

## 1. 项目概述

### 1.1 项目名称

2D Flappy Bird 风格小游戏

### 1.2 开发环境

| 项目 | 内容 |
|---|---|
| 游戏引擎 | 团结引擎 1.9.0 |
| 开发语言 | C# |
| 游戏类型 | 2D 休闲小游戏 |
| 运行平台 | Windows PC |
| 游戏视角 | 2D 横版视角 |

---

## 2. 需求分析

本游戏需要实现以下核心功能：

| 编号 | 功能 | 说明 |
|---|---|---|
| F01 | 游戏开始界面 | 游戏启动后显示开始提示 |
| F02 | 小鸟控制 | 玩家点击鼠标或按空格键使小鸟向上飞 |
| F03 | 重力下落 | 小鸟在没有输入时受重力影响向下坠落 |
| F04 | 管道生成 | 管道从屏幕右侧按固定间隔生成 |
| F05 | 管道移动 | 管道持续向左移动 |
| F06 | 碰撞检测 | 小鸟碰到管道或地面后游戏结束 |
| F07 | 分数统计 | 小鸟成功穿过一组管道后分数加 1 |
| F08 | 游戏结束界面 | 游戏结束后显示最终得分和重新开始按钮 |
| F09 | 重新开始 | 玩家点击按钮后重新加载当前场景 |
| F10 | 可执行文件导出 | 可以构建生成 Windows 可执行文件 |

---

## 3. 游戏玩法设计

游戏开始后，小鸟位于屏幕左侧或偏左位置。玩家通过点击鼠标左键或按空格键控制小鸟向上飞行。若玩家不进行操作，小鸟会受到重力影响向下坠落。

游戏过程中，管道从屏幕右侧不断生成，并向左移动。玩家需要控制小鸟从上下管道之间的空隙中穿过。每成功穿过一组管道，分数加 1。

当小鸟碰到管道或地面时，游戏结束，显示最终分数。

---

## 4. 系统总体设计

### 4.1 场景结构

项目主要使用一个主场景：

```text
Assets/Scenes/SampleScene.scene
```

场景中的主要对象如下：

```text
Main Camera

GameManager
UIManager
PipeSpawner

Bird
Ground

Canvas
  ReadyPanel
    StartText

  PlayingPanel
    ScoreText

  GameOverPanel
    GameOverTitle
    FinalScoreText
    RestartButton

EventSystem
```

---

### 4.2 目录结构设计

项目资源目录规划如下：

```text
Assets/
  Scenes/
    SampleScene.scene

  Scripts/
    AutoDestroyOffscreen.cs
    GameManager.cs
    UIManager.cs
    BirdController.cs
    ParallaxLooper.cs
    PipeSpawner.cs
    PipeMover.cs
    ScoreZone.cs

  Sprites/
    Bird/
    Pipe/
    Background/
    Ground/
    UI/

  Prefabs/
    PipePair.prefab
```

---

## 5. 游戏对象设计

### 5.1 Bird 对象

`Bird` 是玩家控制的核心对象。

#### 主要组件

| 组件                | 作用               |
| ----------------- | ---------------- |
| SpriteRenderer    | 显示小鸟图片           |
| Rigidbody2D       | 实现重力、速度和物理运动     |
| CircleCollider2D  | 检测小鸟与管道、地面的碰撞    |
| BirdController.cs | 控制小鸟跳跃、碰撞死亡和触发得分 |
| AudioSource       | 播放飞行、碰撞等音效       |

#### 参数

```text
Rigidbody2D:
  Body Type = Dynamic
  Gravity Scale = 2
  Collision Detection = Continuous
  Freeze Rotation Z = true

CircleCollider2D:
  Is Trigger = false
```

---

### 5.2 PipePair 预制体

`PipePair.prefab` 是一组上下管道的预制体，由 `PipeSpawner` 在游戏运行时不断生成。

#### 结构

```text
PipePair
  PipeTop
  PipeBottom
  ScoreZone
```

#### PipeTop / PipeBottom

| 组件             | 作用         |
| -------------- | ---------- |
| SpriteRenderer | 显示管道图片     |
| BoxCollider2D  | 检测小鸟是否撞到管道 |

设置：

```text
Tag = Pipe
Is Trigger = false
```

#### ScoreZone

`ScoreZone` 是管道中间的得分触发区域。

| 组件            | 作用             |
| ------------- | -------------- |
| BoxCollider2D | 作为触发区域检测小鸟是否穿过 |

设置：

```text
Tag = Score
Is Trigger = true
```

当小鸟进入 `ScoreZone` 时，触发加分逻辑。

---

### 5.3 Ground 对象

`Ground` 表示地面区域。

#### 主要组件

| 组件             | 作用         |
| -------------- | ---------- |
| SpriteRenderer | 显示地面图片     |
| BoxCollider2D  | 检测小鸟是否撞到地面 |

设置：

```text
Tag = Ground
Is Trigger = false
```

---

### 5.4 PipeSpawner 对象

`PipeSpawner` 是管道生成器，负责按固定间隔生成 `PipePair.prefab`。

位置：

```text
横屏 16:9:
  X = 9
  Y = 0
  Z = 0
```

参数：

```text
Spawn Interval = 2
Min Y = -1.5
Max Y = 1.5
```

---

## 6. UI 设计

### 6.1 UI 总体结构

UI 使用 `Canvas` 管理，分为三个主要面板：

```text
Canvas
  ReadyPanel
  PlayingPanel
  GameOverPanel
```

---

### 6.2 ReadyPanel

`ReadyPanel` 是游戏开始前的界面。

包含内容：

```text
StartText
```

功能：

* 提示玩家开始游戏。
* 初始状态下显示。
* 玩家点击鼠标或按空格后隐藏。

---

### 6.3 PlayingPanel

`PlayingPanel` 是游戏进行中的界面。

包含内容：

```text
ScoreText
```

功能：

* 显示当前分数。
* 初始分数为 0。
* 每穿过一组管道，分数加 1。
* 游戏结束后隐藏。

---

### 6.4 GameOverPanel

`GameOverPanel` 是游戏结束后的界面。

包含内容：

```text
GameOverTitle
FinalScoreText
```

功能：

* 显示 Game Over 提示。
* 显示最终得分。

---

## 7. 脚本设计

### 7.1 GameManager.cs

`GameManager` 是游戏的全局状态管理器，负责控制游戏状态、分数和重新开始逻辑。

#### 主要职责

| 方法          | 功能       |
| ----------- | -------- |
| StartGame() | 开始游戏     |
| AddScore()  | 增加分数     |
| GameOver()  | 进入游戏结束状态 |
| Restart()   | 重新加载当前场景 |

#### 游戏状态

```csharp
public enum GameState
{
    Ready,
    Playing,
    GameOver
}
```

#### 状态说明

| 状态       | 说明              |
| -------- | --------------- |
| Ready    | 游戏准备阶段，等待玩家输入   |
| Playing  | 游戏进行中，小鸟和管道正常运行 |
| GameOver | 游戏结束，显示结束界面     |

---

### 7.2 BirdController.cs

`BirdController` 控制小鸟的输入、跳跃、碰撞和得分检测。

#### 主要职责

| 功能   | 说明                          |
| ---- | --------------------------- |
| 输入检测 | 检测鼠标点击或空格键                  |
| 小鸟跳跃 | 设置 Rigidbody2D 的 y 方向速度     |
| 碰撞死亡 | 小鸟碰到管道或地面后调用 GameOver       |
| 得分触发 | 小鸟进入 ScoreZone 后调用 AddScore |

#### 核心逻辑

```csharp
rb.velocity = new Vector2(0, jumpVelocity);
```

该语句用于在玩家点击时重置小鸟竖直方向速度，使小鸟向上飞。

---

### 7.3 PipeSpawner.cs

`PipeSpawner` 负责按一定时间间隔生成管道。

#### 主要变量

| 变量             | 说明           |
| -------------- | ------------ |
| pipePairPrefab | 管道预制体        |
| spawnInterval  | 管道生成间隔       |
| minY           | 管道生成的最低 Y 偏移 |
| maxY           | 管道生成的最高 Y 偏移 |

#### 核心逻辑

```csharp
Instantiate(pipePairPrefab, spawnPos, Quaternion.identity);
```

用于在指定位置生成一组新的管道。

---

### 7.4 PipeMover.cs

`PipeMover` 挂载在 `PipePair.prefab` 的父对象上，用于控制整组管道向左移动。

#### 主要变量

| 变量        | 说明     |
| --------- | ------ |
| moveSpeed | 管道移动速度 |
| destroyX  | 管道销毁位置 |

#### 核心逻辑

```csharp
transform.position += Vector3.left * moveSpeed * Time.deltaTime;
```

当管道移动到屏幕左侧之外时，自动销毁：

```csharp
Destroy(gameObject);
```

这样可以避免场景中残留大量无用管道对象。

---

### 7.5 UIManager.cs

`UIManager` 负责管理游戏界面显示和分数文本更新。

#### 主要职责

| 方法                      | 功能       |
| ----------------------- | -------- |
| ShowReady()             | 显示开始界面   |
| ShowPlaying(int score)  | 显示游戏中界面  |
| UpdateScore(int score)  | 更新当前分数   |
| ShowGameOver(int score) | 显示游戏结束界面 |
| OnRestartButtonClick()  | 响应重新开始按钮 |

---

## 8. 关键技术实现

### 8.1 小鸟飞行控制

小鸟使用 `Rigidbody2D` 实现物理运动。游戏开始前，小鸟的物理模拟关闭：

```csharp
rb.simulated = false;
```

玩家第一次点击后：

```csharp
rb.simulated = true;
GameManager.Instance.StartGame();
Flap();
```

这样可以保证游戏开始前小鸟不会自动下落。

---

### 8.2 管道预制体机制

管道被设计成 `PipePair.prefab`，其包含上管道、下管道和得分触发区。游戏运行时，由 `PipeSpawner` 按时间间隔动态生成管道。

这种设计的优点是：

1. 管道结构可以复用。
2. 场景中不需要手动摆放大量管道。
3. 便于统一修改管道大小、间距和移动逻辑。

---

### 8.3 得分检测

得分区域 `ScoreZone` 设置为触发器：

```text
Is Trigger = true
Tag = Score
```

当小鸟进入该区域时，在 `BirdController` 中通过 `OnTriggerEnter2D` 判断：

```csharp
if (other.CompareTag("Score"))
{
    GameManager.Instance.AddScore();
}
```

---

### 8.4 碰撞死亡

小鸟、管道和地面都使用 2D 碰撞体。

当小鸟与非 Trigger 的碰撞体发生碰撞时，调用：

```csharp
OnCollisionEnter2D(Collision2D collision)
```

然后执行死亡逻辑：

```csharp
GameManager.Instance.GameOver();
```

---

### 8.5 UI 状态切换

游戏不同阶段显示不同 UI 面板。

准备阶段：

```text
ReadyPanel 显示
PlayingPanel 隐藏
GameOverPanel 隐藏
```

游戏中：

```text
ReadyPanel 隐藏
PlayingPanel 显示
GameOverPanel 隐藏
```

游戏结束：

```text
ReadyPanel 隐藏
PlayingPanel 隐藏
GameOverPanel 显示
```

---

## 9. 主要参数设计

| 参数                 | 默认值  | 说明          |
| ------------------ | ---- | ----------- |
| Bird Gravity Scale | 3    | 小鸟下落速度      |
| jumpVelocity       | 5    | 小鸟点击后的上升速度  |
| Pipe Move Speed    | 3.5  | 横屏模式下管道移动速度 |
| Spawn Interval     | 2    | 管道生成间隔      |
| Min Y              | -1.5 | 管道随机生成最低位置  |
| Max Y              | 2  | 管道随机生成最高位置  |
| Destroy X          | -10  | 横屏模式下管道销毁位置 |

---

## 10. 标签与碰撞设置

### 10.1 标签设计

| 标签     | 对象                 | 用途      |
| ------ | ------------------ | ------- |
| Pipe   | PipeTop、PipeBottom | 标识管道障碍  |
| Score  | ScoreZone          | 标识得分触发区 |
| Ground | Ground             | 标识地面    |

---

### 10.2 碰撞体设置

| 对象         | Collider 类型      | Is Trigger | 说明     |
| ---------- | ---------------- | ---------- | ------ |
| Bird       | CircleCollider2D | 否          | 检测小鸟碰撞 |
| PipeTop    | BoxCollider2D    | 否          | 检测撞管道  |
| PipeBottom | BoxCollider2D    | 否          | 检测撞管道  |
| ScoreZone  | BoxCollider2D    | 是          | 检测穿过管道 |
| Ground     | BoxCollider2D    | 否          | 检测撞地面  |

---

## 11 常见问题及解决方法

| 问题         | 可能原因                               | 解决方法                                      |
| ---------- | ---------------------------------- | ----------------------------------------- |
| Canvas 不显示 | Canvas 模式错误或 Panel 未启用             | 设置为 Screen Space - Overlay，并检查 Panel 是否启用 |
| 小鸟不下落      | Rigidbody2D 未启用或 simulated 为 false | 点击开始后设置 rb.simulated = true               |
| 小鸟穿过管道     | Collider 设置错误                      | 检查 Pipe Collider 是否未勾选 Is Trigger         |
| 穿过管道不加分    | ScoreZone 标签或 Trigger 设置错误         | 设置 Tag = Score，勾选 Is Trigger              |
| 管道不生成      | PipeSpawner 没绑定 Prefab             | 将 PipePair.prefab 拖入 Pipe Pair Prefab 槽   |
| 分数不更新      | UIManager 未绑定 ScoreText            | 在 Inspector 中绑定 ScoreText                 |

---

## 12. 总结

本项目基于团结引擎 1.9.0 实现了一个 2D Flappy Bird 风格小游戏。项目围绕小鸟控制、管道生成、碰撞检测、分数统计、UI 切换和场景重启等核心功能展开，较完整地覆盖了 2D 游戏开发的基础流程。

通过该项目，我掌握了 Unity / 团结引擎中 GameObject、Component、Rigidbody2D、Collider2D、Prefab、Canvas、Button、Text、SceneManager 等基础知识，并理解一个小型 2D 游戏从场景搭建到构建发布的完整开发过程。
