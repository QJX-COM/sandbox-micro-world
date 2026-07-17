# Assets 初始化指南

## ✅ 已创建的内容

### 1. 完整文件夹结构
```
Assets/
├── Scripts/          # C# 脚本（已有初始系统）
├── Models/           # 3D 模型（需要下载）
├── Textures/         # 贴图和 UI 纹理
├── UI/               # UI 界面和立绘
├── Prefabs/          # 预制体
├── Scenes/           # 场景文件
├── Audio/            # 音频
├── Materials/        # 材质
└── Data/             # 游戏数据（JSON）
```

### 2. 已创建的系统脚本
- ✅ **GameConfig.cs** - 全局游戏配置
- ✅ **PlayerController.cs** - 第三人称角色控制 + 相机
- ✅ **DialogueSystem.cs** - NPC 对话系统
- ✅ **AffectionSystem.cs** - 好感度系统
- ✅ **ResourceSystem.cs** - 资源管理系统

### 3. 已创建的数据配置
- ✅ **characters.json** - 3 个核心 NPC 数据
- ✅ **quests.json** - 3 个主线任务
- ✅ **buildings.json** - 3 种建筑配置

### 4. 占位符资源
- ✅ **Portraits/** - 3 个 NPC 立绘占位符（1x1 PNG）

---

## 📥 需要下载的 3D 模型

### 推荐免费资源网站

| 网站 | 资源 | 用法 |
|------|------|------|
| **Sketchfab** | 中世纪房屋、角色、道具 | 搜索 "free low poly medieval" |
| **Poly Haven** | 环境、建筑、纹理 | CC0 免费素材 |
| **TurboSquid FREE** | 各种 3D 模型 | 搜索 medieval |
| **CGTrader FREE** | 模型和素材 | 免费分类 |
| **Unity Asset Store** | 官方免费资源 | 搜索 "free medieval" |

### 所需模型清单

#### 1. 角色模型（必需）
```
Models/Characters/
├── PlayerCharacter.fbx      # 第三人称角色
├── Hermann.fbx              # NPC: 酒馆老板
├── Edmund.fbx               # NPC: 镇长
└── Harold.fbx               # NPC: 铁匠

推荐来源：
  - Sketchfab: "Low Poly Character Medieval"
  - Unity Asset Store: "Stylized Character Kit"
```

#### 2. 建筑模型（必需）
```
Models/Buildings/
├── Tent.fbx                 # 帐篷
├── WoodenHouse.fbx          # 木屋
├── Campfire.fbx             # 篝火
├── Tavern.fbx               # 酒馆
└── TownHall.fbx             # 镇长府邸

推荐来源：
  - Sketchfab: "Medieval Village Buildings"
  - CGTrader: "Low Poly Medieval Pack"
```

#### 3. 环境模型（可选但推荐）
```
Models/Environment/
├── Tree.fbx                 # 树木
├── Rock.fbx                 # 岩石
├── Grass.fbx                # 草地 Mesh
└── Fence.fbx                # 围栏

推荐来源：
  - Poly Haven: "Low Poly Nature Pack"
  - Sketchfab: "Medieval Environment"
```

#### 4. 道具模型（可选）
```
Models/Props/
├── Barrel.fbx               # 木桶
├── Chest.fbx                # 木箱
├── Anvil.fbx                # 铁砧
└── Torch.fbx                # 火把

推荐来源：
  - Sketchfab: "Medieval Props"
```

---

## 🔧 快速下载步骤

### 方案 A：Sketchfab（推荐）

1. 打开 https://sketchfab.com/search?q=medieval&type=models&license=free
2. 选择模型 → 点击 "Download"
3. 选择 **FBX** 格式
4. 放入 `Assets/Models/` 对应的文件夹
5. Unity 编辑器会自动导入

### 方案 B：Unity Asset Store（推荐新手）

1. 打开 Unity Editor
2. Window → Asset Store
3. 搜索 "free medieval" 或 "low poly medieval"
4. 点击 "Free" 筛选
5. 点击 "Import"

### 方案 C：Poly Haven（高质量）

1. 打开 https://polyhaven.com/models
2. 搜索 "medieval" 或 "building"
3. 下载 FBX 或 GLTF
4. 放入 `Assets/Models/`

---

## 📝 导入后的设置步骤

### 1. 导入 FBX 到 Unity
- 将下载的 FBX 文件复制到 `Assets/Models/` 对应文件夹
- Unity 会自动导入

### 2. 调整模型设置
```
每个模型在 Inspector 中：
  ✓ Model
    └─ Import Settings
       ├─ Rig: Humanoid (如果是角色)
       ├─ Animation: 取决于模型
  ✓ Materials
    └─ Location: Embedded Materials
  ✓ Meshes
    └─ Optimize Mesh: ✓ 勾选
```

### 3. 创建 Prefab
- 将模型从 Hierarchy 拖到 `Assets/Prefabs/` 对应文件夹
- 保存为 Prefab

---

## 🎮 当前可以做什么

✅ **已可以在 Unity 中测试**：
- 游戏系统逻辑（无需美术资源）
- 数据系统（JSON 配置）
- 代码框架结构

❌ **需要先导入模型**：
- 搭建 3D 场景
- 放置 NPC 和建筑
- 完整游戏体验

---

## 🚀 下一步

1. **立即**：在 Unity Editor 中打开项目
   ```
   File → Open Project → 选择这个项目文件夹
   ```

2. **今天**：下载并导入最少所需的模型
   - 1 个角色模型
   - 2 个建筑模型（帐篷、木屋）

3. **这周**：创建第一个场景
   - 创建 Scenes/MainScene.unity
   - 放置地形、建筑、NPC
   - 连接系统脚本

---

## 📞 常见问题

**Q: 必须用真实 3D 模型吗？**  
A: 不必须。初期可以用 Unity 的 primitive（立方体、球体等）作占位符。

**Q: 推荐的模型质量是多少？**  
A: Low Poly（1000-5000 个面）足够 Phase 1。

**Q: 能用 Blender 自己做模型吗？**  
A: 可以，但学习成本高。推荐先用现成资源。

**Q: 导入后模型太大/太小？**  
A: 在 Prefab 的 Transform 中调整 Scale。

---

*祝你开发顺利！😊*
