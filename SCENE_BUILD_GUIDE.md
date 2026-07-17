# 🎮 5分钟快速搭建第一个场景

## 📍 当前位置

项目已准备好，现在我们要：
1. 自动生成演示场景（有占位符）
2. 可选：导入真实 3D 模型

---

## ⚡ 快速开始（1 分钟）

### Step 1: 在 Unity 中打开项目

```
1. 打开 Unity Editor
2. 打开你的项目文件夹
3. 等待编译完成（Console 应该没有红色错误）
```

### Step 2: 一键生成演示场景

```
在 Unity 菜单中：
  Tools → SandboxMicroWorld → Build Demo Scene

等待 3 秒... 场景自动生成！
```

**自动生成了什么？**
- ✅ 绿色地面（50×50）
- ✅ 蓝色玩家角色（中央）
- ✅ 3 个蓝色 NPC（赫尔曼、埃德蒙、哈罗德）
- ✅ 2 个红色建筑（酒馆、镇长府邸）
- ✅ 黄色领地边界标记
- ✅ GameManager（包含所有系统）

### Step 3: 测试游戏

```
按下 Play ▶️ 开始

操作方式：
  • W/A/S/D - 移动
  • 鼠标 - 旋转相机
  • E - 靠近 NPC 时与他们互动
  • B - 打开建造菜单（暂未实现 UI）

预期结果：
  ✓ 能走动
  ✓ 能转动相机
  ✓ 靠近 NPC 时，Console 显示"按下 E 与 XXX 对话"
```

---

## 🎨 可选：导入真实 3D 模型（15 分钟）

当占位符场景能运行后，可以替换成真实模型。

### 方案 A：使用 Unity Asset Store（推荐新手）

```
1. 在 Unity 打开：Window → Asset Store
2. 搜索 "free medieval character" 或 "free medieval village"
3. 选一个评分高的（⭐⭐⭐ 以上）
4. 点 Import → Import All
5. 等待导入完成
```

推荐的资源包：
- "Stylized Character Kit" - 中世纪风格角色
- "Medieval Environment - Low Poly" - 建筑和环境

### 方案 B：从 Sketchfab 手动下载

```
1. 打开 https://sketchfab.com
2. 搜索 "free low poly medieval"
3. 筛选 License = "Free"
4. 点击模型 → Download → 选择 FBX
5. 保存到 Assets/Models/Characters/
```

### 导入模型后的替换步骤

**替换玩家角色：**

```
1. 在 Hierarchy 中找到 "Player/Model"
2. 删除这个蓝色立方体
3. 从 Project 窗口拖一个 3D 模型到 Player 下
4. 调整位置和大小
5. 确保模型有 Collider 组件
```

**替换 NPC：**

```
对每个 NPC（Hermann, Edmund, Harold）：
1. 找到 NPC → Model（蓝色立方体）
2. 删除
3. 拖入新模型
4. 调整 Scale 和 Position
```

**替换建筑：**

```
对每个建筑（Tavern, TownHall）：
1. 删除红色立方体
2. 拖入新模型
3. 调整位置和大小
```

---

## 📊 场景文件位置

```
Assets/
├── Scenes/
│   └── MainScene.unity              ← 你的演示场景
├── Scripts/
│   ├── Core/GameConfig.cs
│   ├── Gameplay/PlayerController.cs
│   └── Systems/...
└── Models/                          ← 你导入的模型放这里
    ├── Characters/
    ├── Buildings/
    └── Environment/
```

---

## 🐛 常见问题

### Q: 按下 Tools 菜单没看到 "Build Demo Scene" 选项？

**A:** 可能脚本还在编译。等待几秒钟，或者：
```
点击 Assets 窗口 → 右键 → Reimport All
然后重启 Unity
```

### Q: 生成场景后全是紫色？

**A:** 材质丢失或材质插槽为空。这是正常的占位符行为。
```
不影响功能，只是视觉问题。
如果要修复：
  • 给 Plane 添加标准材质
  • 把颜色改成绿色
```

### Q: 玩家按下 Play 后看不到游戏场景？

**A:** 相机可能不在正确位置。
```
1. 检查 Hierarchy 中的 MainCamera
2. 设置 Position 为 (0, 2, -5)
3. 设置 Rotation 为 (0, 0, 0)
4. 重新按 Play
```

### Q: 模型导入后太大或太小？

**A:** 调整 Scale。
```
在 Inspector 中找到模型 → Transform → Scale
  • 太大：改为 0.1 或 0.01
  • 太小：改为 10 或 100
```

### Q: 怎么知道系统有没有正确运行？

**A:** 看 Console。
```
1. Window → General → Console
2. 应该看到：
   ✓ [GameConfig] 沙盒微世界 v0.1.0 initialized
   ✓ [DialogueSystem] Loaded dialogues for 3 NPCs
   ✓ [ResourceSystem] Initialized
   等等...
   
3. 没有红色的 "ERROR" 信息
```

---

## 🎯 验收清单

- [ ] 在 Unity 中打开项目
- [ ] Console 无红色错误
- [ ] Tools 菜单中看到 "Build Demo Scene"
- [ ] 点击"Build Demo Scene"后自动创建 MainScene.unity
- [ ] 按 Play 能看到绿色地面
- [ ] 能用 WASD 移动（蓝色角色）
- [ ] 能用鼠标转动相机
- [ ] 靠近蓝色 NPC 按 E，Console 显示"与 XXX 对话"
- [ ] 按 B，Console 显示"打开建造菜单"

所有 ✅ 完成后，你就有了一个可运行的 demo！

---

## 🚀 下一步

✨ **场景成功运行后**：

1. **导入真实模型**（可选）
   - 从 Asset Store 或 Sketchfab 下载
   - 替换占位符

2. **实现对话 UI**
   - Assets/Scripts/UI/ 中创建 DialogueUI.cs
   - 弹出对话面板

3. **实现建造 UI**
   - Assets/Scripts/UI/ 中创建 BuildingUI.cs
   - 让玩家选择建造什么

4. **连接任务系统**
   - 完成任务时解锁对话选项

---

## 📞 卡住了？

1. **重启 Unity** - 有时候能神奇地解决问题
2. **查看 Console** - 错误信息会告诉你发生了什么
3. **检查 Tags** - 确保 "Player" 和 "NPC" tags 已创建
4. **重新导入** - 右键项目 → Reimport All

---

祝你开发顺利！🎉

