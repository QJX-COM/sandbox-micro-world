# 🎬 在 Unity 编辑器中一键生成演示场景

## 📍 概述

我已经为你创建了一个自动化场景生成脚本。只需在 Unity 中点几下，就能自动生成一个完整的可玩场景！

---

## ✨ 包含什么

这个脚本会自动创建：

| 元素 | 说明 | 颜色 |
|------|------|------|
| **Ground** | 50×50 的平面地面 | 绿色 |
| **Player** | 玩家角色 | 蓝色 |
| **Hermann/Edmund/Harold** | 3 个 NPC | 浅蓝色 |
| **Tavern/TownHall** | 2 个建筑 | 红色 |
| **PlayerLand** | 玩家领地边界 | 黄色 |
| **GameManager** | 所有系统（DialogueSystem、AffectionSystem 等） | - |
| **MainScene.unity** | 场景文件 | - |

---

## 🚀 使用方式

### Step 1: 确保项目已打开

```
1. Unity Editor 打开
2. 打开你的项目
3. 等待编译完成（Console 应该没有红色错误）
```

### Step 2: 运行场景生成脚本

在 Unity 菜单栏找到：

```
Tools → SandboxMicroWorld → Build Demo Scene
```

点击！自动生成场景...

### Step 3: 等待完成

Console 会显示：

```
[SceneBuilder] 开始构建演示场景...
[SceneBuilder] ✓ GameManager 已创建，包含所有系统
[SceneBuilder] ✓ 玩家已创建（蓝色立方体）
[SceneBuilder] ✓ NPC 'Hermann' 已创建
[SceneBuilder] ✓ NPC 'Edmund' 已创建
[SceneBuilder] ✓ NPC 'Harold' 已创建
[SceneBuilder] ✓ 建筑 'Tavern' 已创建
[SceneBuilder] ✓ 建筑 'TownHall' 已创建
[SceneBuilder] ✓ 玩家领地标记已创建（黄色角标）
[SceneBuilder] ✅ 演示场景构建完成！
```

**就这样！场景自动生成完毕！**

---

## 🎮 开始测试

### 按下 Play 按钮

```
Hierarchy 左上角有一个大的 Play ▶️ 按钮
点击它开始游戏
```

### 操作控制

| 按键 | 功能 |
|------|------|
| **W/A/S/D** | 移动玩家角色 |
| **鼠标移动** | 旋转相机 |
| **E** | 与 NPC 交互（靠近时） |
| **B** | 打开建造菜单 |

### 预期效果

✅ **你应该能看到**：
- 绿色地面
- 蓝色的你（玩家）在中央
- 3 个浅蓝色的 NPC
- 2 个红色的建筑
- 4 个黄色的领地角标

✅ **你应该能做到**：
- 用 WASD 走动
- 用鼠标转动相机
- 走到 NPC 旁边后按 E（Console 会显示"与 XXX 对话"）
- 按 B（Console 会显示"打开建造菜单"）

✅ **Console 日志**：
```
[GameConfig] 沙盒微世界 v0.1.0 initialized
[DialogueSystem] DialogueSystem initialized
[AffectionSystem] AffectionSystem initialized
[ResourceSystem] ResourceSystem initialized
[BuildingSystem] BuildingSystem initialized
[QuestSystem] QuestSystem initialized
```

---

## 📂 生成的文件位置

```
Assets/
├── Scenes/
│   └── MainScene.unity              ← 新生成的场景
└── ...（其他文件不变）
```

---

## ⚠️ 重要：创建 Tags

如果你看到 Console 中有关于 "tag 'Player' not found" 的警告，需要手动创建 tags：

```
1. Project Settings → Tags and Layers
2. 在 Tags 下添加：
   ✓ Player
   ✓ NPC
   ✓ Building
```

---

## 🎨 后续：替换为真实模型

当占位符场景能正常运行后，你可以替换成真实 3D 模型：

### 下载模型

**推荐方式 1：Unity Asset Store**
```
Window → Asset Store
搜索 "free medieval character"
点击 Import
```

**推荐方式 2：Sketchfab**
```
https://sketchfab.com
搜索 "free low poly medieval"
下载 FBX
```

### 导入到项目

```
1. 下载的 FBX 文件复制到 Assets/Models/Characters/ 等
2. Unity 自动导入
3. 拖到 Hierarchy 中
4. 调整位置和大小
```

### 替换占位符

```
1. 删除旧的蓝色/红色立方体
2. 拖入新的 3D 模型
3. 调整 Transform
4. 重新 Play 测试
```

详见 **ASSETS_README.md**

---

## 🐛 常见问题

### Q: 找不到 "Tools → SandboxMicroWorld" 菜单？

**A:** 脚本可能还在编译。
```
1. 等待 Console 编译完成
2. 如果还是不行，重启 Unity
3. 或者重新导入脚本：Assets → Reimport All
```

### Q: 场景全是紫色/黑色？

**A:** 这是材质丢失的表现。不影响功能。
```
占位符就是这样，后面替换成真实模型就好看了。
```

### Q: 按 Play 后看不到东西？

**A:** 相机可能方向不对。
```
Hierarchy 中找到 MainCamera
检查 Position 是否正确（应该在 (0, 2, -5)）
```

### Q: 为什么 NPC 是立方体？

**A:** 这是占位符。你导入真实模型后可以替换它。

### Q: 系统有没有正确初始化？

**A:** 看 Console。应该看到所有系统的初始化日志（没有红色错误）。

---

## ✅ 验收清单

- [ ] 在 Unity 中打开项目（无红色错误）
- [ ] 创建必需的 Tags（Player, NPC, Building）
- [ ] Tools → SandboxMicroWorld → Build Demo Scene
- [ ] 场景自动生成完成
- [ ] 按 Play 看到绿色地面和蓝色角色
- [ ] WASD 能移动
- [ ] 鼠标能转动相机
- [ ] E 能与 NPC 交互
- [ ] Console 有所有系统的初始化日志

---

🎉 **完成以上步骤后，你就有了一个可运行的 demo！**

接下来可以：
1. 导入真实模型
2. 实现 UI（对话、建造菜单）
3. 连接游戏系统逻辑

