# 🎮 沙盒微世界 — Unity 项目启动指南

## ✅ 当前项目状态

项目已初始化，包含：

- ✅ 完整的目录结构
- ✅ 核心游戏系统脚本（5 个）
- ✅ 游戏数据配置（JSON）
- ✅ UI 占位符资源
- ❌ 3D 模型（需要下载）
- ❌ 主场景（需要创建）

---

## 🚀 立即开始（5 分钟）

### 1️⃣ 在 Unity 中打开项目

```
1. 打开 Unity Hub
2. 点击 "添加项目" → 选择项目文件夹：
   d:\Myself_Work\inspiration_project\sandbox-micro-world.worktrees\agents-project-startup-check
3. 选择 Unity 6000.5.4f1（或你安装的最新版本）
4. 等待项目导入
```

**预期结果**：
- ✅ Project 窗口显示 Assets/ 文件夹
- ✅ Console 无红色错误
- ✅ 在 Console 中看到 "[GameConfig] 沙盒微世界..." 的初始化日志

### 2️⃣ 检查脚本是否正确导入

打开 **Assets/Scripts/Core/GameConfig.cs**，确保代码没有红色错误。

```
Assets/Scripts/
├── Core/
│   └── GameConfig.cs          ← 游戏全局配置
├── Gameplay/
│   ├── PlayerController.cs     ← 第三人称控制
│   └── NPCInteraction.cs       ← NPC 交互
└── Systems/
    ├── DialogueSystem.cs       ← 对话系统
    ├── AffectionSystem.cs      ← 好感度系统
    ├── ResourceSystem.cs       ← 资源系统
    ├── BuildingSystem.cs       ← 建造系统
    └── QuestSystem.cs          ← 任务系统
```

---

## 📥 下载 3D 模型（20 分钟）

### 最简单的方式：Unity Asset Store（推荐新手）

1. 在 Unity 打开：**Window → Asset Store**
2. 搜索：`"free medieval character"`
3. 选一个有 ⭐⭐⭐ 以上的
4. 点击 **Import** → **Import All**
5. 等待导入完成

### 手动下载方式：Sketchfab

1. 打开 https://sketchfab.com/
2. 搜索：`free low poly medieval character`
3. 筛选：License = `Free`
4. 选择一个模型
5. 点击 **Download** → 选择 **FBX**
6. 保存到 `Assets/Models/Characters/`

**最小化素材包**（只下载这些即可开始）：
- 1 个 Player Character（任意中世纪人物模型）
- 2 个简单建筑（房子或帐篷）
- 可选：1 个地面纹理

---

## 🎨 创建第一个场景（10 分钟）

### Step 1: 创建新场景

```
1. 右键 Assets/Scenes/
2. Create → Scene
3. 命名：MainScene
4. 双击打开
```

### Step 2: 设置基本环境

```
右键 Hierarchy → 3D Object 创建以下物体：

1. Plane (地面)
   - 名称：Ground
   - Scale: (20, 1, 20)  # 放大 20 倍

2. Directional Light (太阳)
   - 名称：Sun
   - Rotation: (50, -30, 0)
   - Intensity: 1.2

3. Camera
   - 重命名为：MainCamera
   - 注意：已经有 Main Camera 了，删除重复的
```

### Step 3: 添加游戏管理器

```
Hierarchy 中右键 → Create Empty
  - 名称：GameManager
  - Add Component:
    ├─ GameConfig (脚本)
    ├─ DialogueSystem
    ├─ AffectionSystem
    ├─ ResourceSystem
    ├─ BuildingSystem
    └─ QuestSystem
```

### Step 4: 创建玩家

```
Hierarchy 中右键 → Create Empty
  - 名称：Player
  - Position: (0, 0, 0)
  - Add Component:
    ├─ CharacterController (内置组件)
    └─ PlayerController (脚本)

然后添加相机：
  - 右键 Player → 3D Object → Cube
    - 名称：CameraTarget
    - Position: (0, 2, 0)
    - Scale: (0.1, 0.1, 0.1)
  - 把 MainCamera 拖到 CameraTarget 下作为子物体
    - Position: (0, 0, 3)
```

### Step 5: 添加 NPC

```
对于每个 NPC（赫尔曼、埃德蒙、哈罗德）：

Hierarchy → 右键 → Create Empty
  - 名称：Hermann
  - Position: (5, 0, 5)
  - Add Component:
    ├─ Sphere Collider (Trigger 勾选)
    ├─ NPCInteraction
    - npcId: "hermann"
    - npcName: "赫尔曼"

可以先用 Cube 代替 3D 模型：
  - 右键 Hermann → 3D Object → Cube
    - 命名：Model
    - Scale: (1, 2, 1)  # 人形
```

---

## ⚙️ 脚本快速参考

### 常用快捷键（在游戏中）
| 键 | 功能 |
|----|------|
| **W/A/S/D** | 移动 |
| **鼠标** | 转动相机 |
| **E** | 与 NPC 交互（靠近时） |
| **B** | 打开建造菜单 |

### 脚本使用示例

```csharp
// 获取资源系统
var resources = ResourceSystem.Instance;
resources.AddResource("wood", 100);
bool canBuild = resources.HasResource("wood", 50);

// 获取好感度系统
var affection = AffectionSystem.Instance;
affection.AddAffection("hermann", 10);
int hearts = affection.GetHearts("hermann"); // 0-5 颗心

// 获取任务系统
var quests = QuestSystem.Instance;
quests.CompleteQuest("q001_enter_town");
bool done = quests.IsQuestCompleted("q002_get_land");
```

---

## 🐛 常见问题

### Q: 打开项目后 Console 有错误？
**A:** 脚本导入可能需要等待。刷新一下：
```
右键项目文件夹 → Reimport All
```

### Q: 我怎么知道脚本有没有问题？
**A:** Window → General → Console，查看是否有红色错误。

### Q: 我想测试代码，不想等美术资源？
**A:** 可以！用 Unity 的基础形状（Cube、Sphere）代替模型。代码逻辑和模型无关。

### Q: 如何替换占位符图片？
**A:** 
1. 拖一张新图片到 `Assets/UI/Portraits/`
2. 将旧图片删除或改名
3. Unity 会自动重新导入

### Q: 模型导入后很大/很小怎么办？
**A:** 
```
在 Inspector 中调整 Scale：
  - 太大：Scale 改为 0.1 或 0.01
  - 太小：Scale 改为 10 或 100
```

---

## 📋 下一步任务清单

- [ ] 在 Unity 中打开项目
- [ ] 检查 Console 无错误
- [ ] 从 Asset Store 下载 1 个模型
- [ ] 创建 MainScene.unity
- [ ] 设置基本环境（地面、光）
- [ ] 创建 GameManager 和游戏系统
- [ ] 创建 Player 角色
- [ ] 创建 3 个 NPC（先用 Cube）
- [ ] 按下 Play 看是否有错误
- [ ] 尝试按 W/A/S/D 移动
- [ ] 靠近 NPC 按 E（查看 Console 日志）

---

## 🎯 这周的目标

**目标**：有一个可以走动、可以和 NPC 交互的 demo

**时间**：3-5 小时

**成果**：
- ✅ 能在 Unity 中看到 3D 场景
- ✅ 能控制角色走动
- ✅ 能接近 NPC 并交互（Console 显示信息）
- ✅ 系统日志在 Console 中正常运行

---

## 📞 卡住了？

1. **检查 Console**（Ctrl+Shift+C）— 是否有错误信息？
2. **查看脚本** — 代码有没有红色波浪线？
3. **重新导入** — 右键项目 → Reimport All
4. **重启 Unity** — 有时候能解决奇怪的问题

---

## 🎉 祝你开发顺利！

一旦有了基础框架和模型，后续开发会很快。

**记住**：不追求完美，追求"能玩"。✨

