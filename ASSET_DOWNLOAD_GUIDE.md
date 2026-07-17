# 📦 高质量素材下载指南（混合方案）

> 快速下载免费 3D 模型，打造初版可玩演示

---

## 🎯 方案说明

```
✅ 下载：高质量角色模型 + 建筑模型
⏭️ 保留：占位符用于其他场景元素
⏱️ 目标：3-4 小时内完成初版 Demo
```

---

## 📋 推荐素材清单（全部免费）

### 1️⃣ **角色模型** 👤

| 资源名称 | 用途 | 大小 | 质量 |
|---------|------|------|------|
| **Knight Male Character Pack** | 玩家角色 | ~50MB | ⭐⭐⭐⭐ |
| **Female Character Pack** | NPC 角色 | ~40MB | ⭐⭐⭐⭐ |
| **Peasant NPC Pack** | 普通 NPC | ~30MB | ⭐⭐⭐ |

### 2️⃣ **建筑模型** 🏠

| 资源名称 | 用途 | 大小 | 质量 |
|---------|------|------|------|
| **Modular Building Set** | 房屋/建筑 | ~80MB | ⭐⭐⭐⭐ |
| **Farm Building Pack** | 农场/仓库 | ~60MB | ⭐⭐⭐ |

### 3️⃣ **环境素材** 🌳（可选）

| 资源名称 | 用途 | 大小 | 质量 |
|---------|------|------|------|
| **Terrain Grass Ground** | 地面纹理 | ~20MB | ⭐⭐⭐ |
| **LowPoly Tree Pack** | 树木/植被 | ~30MB | ⭐⭐⭐ |

---

## 🚀 3 步快速下载

### Step 1️⃣: 登录 Unity 账号

```
1. 打开浏览器
2. 进入 Unity Asset Store：
   https://assetstore.unity.com

3. 点击右上角登录
   用你的 Unity 账号登录
   
   💡 没有账号？创建免费账号即可
```

### Step 2️⃣: 搜索并添加到库

```
在 Asset Store 中逐个搜索：

【第一个资源】Knight Male Character Pack
  1. 搜索框输入：Knight Male Character
  2. 找到官方资源（通常排在最前）
  3. 点击"Add to My Assets"（添加到我的资源库）
  ✓ 免费，无需支付

【重复步骤】
  依次添加其他推荐资源：
  ✓ Female Character Pack
  ✓ Modular Building Set  
  ✓ Farm Building Pack
  ✓ Terrain Grass Ground
  ✓ LowPoly Tree Pack
```

### Step 3️⃣: 用 Unity 下载

```
打开 Unity Hub → Installs

不同 Unity 版本的做法不同：

【Unity 6.x】
1. 打开项目
2. Window → Asset Store
3. 搜索下载好的资源
4. 点击 Import

【Unity 2023.x 及更早】
1. 打开项目
2. Asset Store 窗口会自动打开
3. 在"My Assets"中找到你的资源
4. 点 Download
5. 导入时选择文件夹
```

---

## 📥 导入步骤详解

### 方法 A: 通过 Unity Hub 下载（推荐）

```
1️⃣ 登录 Asset Store

   https://assetstore.unity.com
   右上角登录你的 Unity 账号

2️⃣ 找到资源并"Add to My Assets"

   搜索框输入资源名
   ↓
   找到官方资源（绿色徽章）
   ↓
   点"Add to My Assets"
   ↓
   确认添加

3️⃣ 打开 Unity 并导入

   Unity 中：
   Window → Asset Store
   ↓
   点"My Assets"
   ↓
   找到下载好的资源
   ↓
   点"Import"按钮

4️⃣ 选择导入位置

   Import 窗口弹出
   ↓
   勾选要导入的文件
   ↓
   点"Import"
   
   等待导入完成（1-5 分钟）
```

### 方法 B: 手动下载（备选）

```
如果 Asset Store 导入有问题：

1️⃣ 在网页 Asset Store 上下载

   my.unity.com → My Assets
   ↓
   找到资源
   ↓
   点"Download"
   ↓
   会下载 .unitypackage 文件

2️⃣ 导入到项目

   保存 .unitypackage 文件到本地
   ↓
   在 Unity 中：
   Assets → Import Package → Custom Package...
   ↓
   选择下载的 .unitypackage 文件
   ↓
   点"Import"

3️⃣ 等待导入完成

   可能需要 2-5 分钟
```

---

## 📊 推荐导入顺序

```
推荐按这个顺序导入，避免依赖问题：

1️⃣ Knight Male Character Pack
   (玩家角色，最重要)
   
2️⃣ Female Character Pack  
   (NPC 角色)
   
3️⃣ Modular Building Set
   (主要建筑)
   
4️⃣ Farm Building Pack
   (补充建筑)
   
5️⃣ Terrain Grass Ground
   (环境细节)
   
6️⃣ LowPoly Tree Pack
   (植被装饰)
```

---

## 🎨 导入后的项目结构

```
导入完毕后，你的 Assets 文件夹会像这样：

Assets/
  ├── Scripts/              (已有)
  ├── Data/                 (已有)
  ├── Models/               (已有的占位符)
  │   └── ...
  │
  ├── Knight/               (新增 - 角色)
  │   ├── Models/
  │   ├── Animations/
  │   ├── Materials/
  │   └── Prefabs/
  │
  ├── Characters/           (新增 - NPC)
  │   ├── Female/
  │   └── ...
  │
  ├── Buildings/            (新增 - 建筑)
  │   ├── Modular/
  │   ├── Farm/
  │   ├── Materials/
  │   └── Prefabs/
  │
  ├── Environments/         (新增 - 环保)
  │   ├── Terrain/
  │   ├── Vegetation/
  │   └── Materials/
  │
  └── UI/                   (已有)
```

---

## ⚙️ 导入常见问题

### Q: 导入时卡住了怎么办？

```
A: 这是正常的，大型资源包可能需要 5-10 分钟

检查：
  1. 看 Console 是否在编译
  2. 磁盘空间是否充足（至少 10GB）
  3. 磁盘速度（SSD > HDD）

解决：
  • 等待编译完成，不要关闭 Unity
  • 如果超过 15 分钟没反应，重启 Unity
```

### Q: 导入后看不到文件怎么办？

```
A: 可能是文件夹隐藏了

解决：
  1. Project 窗口
  2. 右上角三个点 (...) 菜单
  3. Show in Explorer
  4. 看文件是否真的导入了
  
  如果没有：
  • 右键 Assets 文件夹
  • Reimport All
  • 重启 Unity
```

### Q: 导入后报错怎么办？

```
A: 检查 Console 看什么错误

常见错误：
  1. "材质找不到" → 说明部分依赖没导
     解决：确保导入了所有文件
  
  2. "Shader 错误" → 资源包需要特定渲染管线
     解决：检查项目是 URP 还是 Built-in
  
  3. "脚本错误" → 资源包中的脚本有问题
     解决：删除冲突的脚本，手动管理

大多数情况下，重启 Unity 就能解决
```

### Q: 资源太大导入失败？

```
A: 可以分批导入

  1. 下载时勾选"Exclude"来去掉大文件
  2. 优先导入 Models 和 Materials
  3. 不导入 Example Scenes（示例场景占空间）
  4. 不导入 Documentation（文档占空间）
  
  通常只需要：
  ✓ Models 文件夹
  ✓ Materials 文件夹
  ✓ Animations 文件夹
  ✓ Textures 文件夹
  
  不需要：
  ✗ Examples
  ✗ Docs
  ✗ Demos
  ✗ WebGL 构建文件
```

---

## ✅ 验证导入成功

```
导入完毕后检查：

□ Project 窗口能看到新的文件夹
  ├── Knight/
  ├── Characters/
  ├── Buildings/
  └── Environments/

□ 每个文件夹中都有 Models/Materials/Animations

□ Console 中没有红色 ERROR

□ 可以通过 Prefab 看到 3D 模型

全部 ✓ → 导入成功！
```

---

## 🔄 下一步：更新场景生成器

导入完成后，我会帮你：

```
1. 更新 SceneBuilder.cs
   使用真实模型代替占位符

2. 自动创建 Prefab
   从导入的模型创建预制体

3. 更新场景
   用新模型生成演示场景

4. 测试场景
   按 Play 验证所有模型显示正常
```

---

## 📝 总结

```
🎯 目标：
  ✓ 下载 6 个高质量免费资源
  ✓ 导入到项目
  ✓ 准备用于演示场景

⏱️ 预计时间：
  • 下载：10-20 分钟（取决于网速）
  • 导入：15-30 分钟（取决于 SSD 速度）
  • 总计：30 分钟到 1 小时

💾 所需磁盘空间：
  • 总大小：~300MB
  • 导入后占用：~1-2GB（包括缓存和导入）
  • 确保有 5-10GB 可用空间

🚀 完成后：
  所有模型就绪，可以开始更新演示场景
```

---

## 🆘 需要帮助？

如果导入过程有问题，告诉我：

```
1. 你在哪一步卡住了
2. Console 有什么错误信息
3. 导入的是哪个资源包

我会帮你解决！
```

---

**准备好了吗？现在就去 Asset Store 下载吧！** 🎨

