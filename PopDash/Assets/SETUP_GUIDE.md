# PopDash — Unity 场景搭建指南

> Unity 2022.3 LTS · 2D 超休闲 · 红→蓝→黄→绿 循环点击

---

## 一、颜色参考（HEX）

| 顺序 | 颜色 | HEX     | Unity RGB              |
|------|------|---------|------------------------|
| 1    | 红   | #FF0000 | (1, 0, 0)              |
| 2    | 蓝   | #0033FF | (0, 0.2, 1)            |
| 3    | 黄   | #FFEB00 | (1, 0.92, 0)           |
| 4    | 绿   | #00D933 | (0, 0.85, 0.2)         |

脚本定义见 `Assets/Scripts/Core/Colors.cs`（类名 `GameColors`）。

**快捷创建 Material：** 菜单栏 → **PopDash → Create Color Materials**

---

## 二、创建方块 Sprite（10 秒）

1. 菜单栏 → **PopDash → Create Block Square Sprite**
2. 会在 `Assets/Sprites/BlockSquare.png` 生成 64×64 白色正方形

---

## 三、创建方块预制体（Block Prefab）

1. **Hierarchy** 右键 → **2D Object → Sprites → Square**（或用上一步生成的 BlockSquare）
2. 重命名为 `Block`
3. 添加组件：
   - **Box Collider 2D**（默认已有则保留）
   - **Block** 脚本（`Assets/Scripts/Gameplay/Block.cs`）
4. **Sprite Renderer**：
   - Sprite：拖入 `BlockSquare`
   - Color：白色（运行时由脚本染色）
   - Order in Layer：1
5. 将 `Block` 从 Hierarchy **拖到** `Assets/Prefabs/` 文件夹（先建 Prefabs 文件夹）
6. 删除 Hierarchy 里的 Block 实例

---

## 四、搭建主场景

打开 `Assets/Scenes/SampleScene.unity`，按下面结构创建：

### 4.1 摄像机

- 选中 **Main Camera**
- Projection：**Orthographic**
- Size：**5**（竖屏可改为 6~8）
- Background：深色，如 `#1A1A2E`

### 4.2 游戏管理器（空物体）

创建空物体 `--- MANAGERS ---`，其下创建：

| 子物体        | 挂载脚本                          |
|---------------|-----------------------------------|
| GameManager   | `GameManager.cs`                  |
| ColorManager  | `ColorManager.cs`                 |
| AudioManager  | `AudioManager.cs` + Audio Source  |
| BlockSpawner  | `BlockSpawner.cs`                 |

**BlockSpawner 设置：**
- Block Prefab：拖入刚做的 Block 预制体
- Initial Spawn Interval：`1.8`
- Min Spawn Interval：`0.45`

**AudioManager 设置：**
- 从 [Pixabay 音效](https://pixabay.com/sound-effects/search/pop/) 下载：
  - 正确点击：短促「pop」音 → 拖到 **Correct Clip**
  - 错误：短促「buzz/error」音 → 拖到 **Wrong Clip**
- 放入 `Assets/Audio/` 文件夹

### 4.3 UI（Canvas）

1. **Hierarchy** 右键 → **UI → Canvas**
2. Canvas Scaler：
   - UI Scale Mode：**Scale With Screen Size**
   - Reference Resolution：`1080 × 1920`（竖屏超休闲标准）
   - Match：**0.5**

#### 分数文字

- Canvas 下 → **UI → Text - TextMeshPro**（首次会提示 Import TMP Essentials，点 Import）
- 命名 `ScoreText`
- 文字：`得分: 0`
- 字体大小：48，对齐：顶部居中
- Rect Transform：Anchor 顶部，Pos Y：-80

#### 下一颜色提示

- 再建 TMP Text：`NextColorText`，文字 `下一个: 红`
- 字体大小：36，Pos Y：-160
- 建 **UI → Image**，命名 `NextColorIndicator`
- 大小 60×60，Pos Y：-230，颜色先设红色

#### 游戏结束面板

- Canvas 下建空物体 `GameOverPanel`
- 添加 **Image** 作为半透明背景（Color Alpha：200）
- Stretch 全屏
- 子物体：
  - `FinalScoreText`（TMP）：`最终得分: 0`，字号 56
  - `BeatPercentText`（TMP）：`你击败了 0% 的玩家`，字号 40
  - `RestartButton`（UI → Button - TextMeshPro）：文字 `再玩一次`

### 4.4 UI Manager

1. Canvas 上挂 **UIManager.cs**
2. Inspector 拖引用：

| 字段               | 拖入对象              |
|--------------------|-----------------------|
| Score Text         | ScoreText             |
| Next Color Text    | NextColorText         |
| Next Color Indicator | NextColorIndicator  |
| Game Over Panel    | GameOverPanel         |
| Final Score Text   | FinalScoreText        |
| Beat Percent Text  | BeatPercentText       |
| Restart Button     | RestartButton         |

3. **GameOverPanel** 默认 **取消勾选** Active（脚本 Start 也会隐藏）

---

## 五、运行验证（10 分钟验证法）

1. 点 **Play**
2. 0.5 秒后应出现随机彩色方块
3. 顶部显示「下一个: 红」→ 只点**红色**方块
4. 点对：方块消失、得分 +1、顺序变蓝
5. 点错颜色：游戏结束，显示得分和「你击败了 XX% 的玩家」
6. 每 10 分：方块出现更快
7. 点「再玩一次」重新开始

**常见报错：**

| 报错 | 解决 |
|------|------|
| Block Prefab 未赋值 | BlockSpawner 拖入预制体 |
| 点击无反应 | 确认 Block 有 BoxCollider2D；Main Camera 带 Audio Listener |
| TMP 报错 | Window → TextMeshPro → Import TMP Essential Resources |
| 方块不显示 | Sprite Renderer 的 Sprite 是否赋值 |

---

## 六、脚本一览

```
Assets/Scripts/
├── Core/
│   ├── Colors.cs          # 四色定义 + HEX
│   ├── ColorManager.cs    # 红→蓝→黄→绿 顺序
│   └── GameManager.cs     # 得分、胜负、难度
├── Gameplay/
│   ├── Block.cs             # 点击判定 + 爆炸消失
│   └── BlockSpawner.cs      # 随机生成方块
├── Audio/
│   └── AudioManager.cs      # PlayOneShot 音效
├── UI/
│   └── UIManager.cs         # 分数 + Game Over
└── Editor/
    └── GameSetupHelper.cs   # 菜单快捷工具
```

---

## 七、一键搭建（推荐）

菜单栏 → **PopDash → Setup Game Scene**

自动创建/补全：
- 所有管理器（GameManager、ColorManager、BlockSpawner 等）
- 触屏点击支持
- 运行时 UI（分数、下一颜色、Game Over）
- Block 预制体（若不存在）

然后直接 **Play** 即可。

---

## 八、Day 2 新功能

- **方块从顶部下落**，掉出屏幕自动消失
- **每 10 分**：生成更快 + 下落更快
- **触屏支持**（手机可玩）
- **最高分存档**（PlayerPrefs，Game Over 显示新纪录）
- **UI 自动创建**（无需手动拖 Canvas）

---

## 九、下一步可交给 Cursor 的迭代

跑通第一版后，可以用中文继续描述需求，例如：

- 「把方块改为从屏幕顶端下落，速度随分数递增」
- 「点击正确时加粒子爆炸效果」
- 「用 PlayerPrefs 存最高分」
- 「改进 Game Over UI，字体换 Oswald」

---

**完成 Day 1 的标志：能 Play、能点对第一个红色方块、得分 +1。** 👊
