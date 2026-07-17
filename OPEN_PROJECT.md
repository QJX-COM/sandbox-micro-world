# 🚀 如何打开你的项目

> 一步一步教你在 Unity 中打开项目

---

## ⚡ 快速步骤（2 分钟）

### Step 1️⃣: 打开 Unity Hub

```
找到 Unity Hub 图标并双击
或
Windows 开始菜单 → 搜索"Unity Hub"
```

### Step 2️⃣: 点击"添加项目"

```
Unity Hub 打开后，你会看到：

┌─────────────────────────────────┐
│      Unity Hub                  │
├─────────────────────────────────┤
│                                 │
│  Projects  Installs  ...        │ ← Projects 选项卡
│                                 │
│  [+ 新建项目] [📁 添加项目]     │
│              ↑                  │
│          点这个                  │
│                                 │
└─────────────────────────────────┘
```

### Step 3️⃣: 选择项目文件夹

```
在打开的文件夹窗口中：

找到你的项目文件夹：
  d:\Myself_Work\inspiration_project\
    sandbox-micro-world.worktrees\
      agents-project-startup-check

↓

点击这个文件夹
点击"选择文件夹"
```

### Step 4️⃣: 等待项目打开

```
Unity Hub 会自动检测项目并打开

可能需要 1-2 分钟用于：
  ✓ 导入项目
  ✓ 编译脚本
  ✓ 生成缓存

看到 Unity Editor 界面就成功了！
```

---

## 📋 详细步骤

### 方法 1：通过 Unity Hub（推荐）

#### Step 1: 打开 Unity Hub

```
找到桌面或开始菜单中的 Unity Hub 图标
双击打开
```

#### Step 2: 进入 Projects 选项卡

```
Unity Hub 打开后：

┌────────────────────────────┐
│  Projects | Installs | ... │ ← 点 Projects
└────────────────────────────┘

你应该看到：
  • Your Projects（空的）
  • [+ 新建项目]
  • [📁 添加项目] ← 点这个
```

#### Step 3: 浏览选择项目

```
点击"添加项目"后，打开文件选择窗口

导航到项目文件夹：
  d:\Myself_Work\inspiration_project\
    sandbox-micro-world.worktrees\
      agents-project-startup-check   ← 选这个文件夹

点击"选择文件夹"
```

#### Step 4: 打开项目

```
Unity Hub 会显示项目

点击项目卡片上的项目名称
或者点击"打开"按钮

↓

Unity Editor 启动...（可能需要 1-2 分钟）

等待编译完成
```

---

## 🖼️ 图文版本

### 界面截图

```
Unity Hub 界面：

┌──────────────────────────────────────┐
│           Unity Hub                  │
├──────────────────────────────────────┤
│ Projects | Installs | Favorites | ...│
├──────────────────────────────────────┤
│                                      │
│ Your Projects:                       │
│                                      │
│   [+ 新建项目]   [📁 添加项目]      │
│                        ↑             │
│                   点这个按钮          │
│                                      │
│ 最近项目：                           │
│   (如果之前打开过，会列在这)         │
│                                      │
└──────────────────────────────────────┘
```

### 选择文件夹

```
添加项目后出现文件选择对话框：

┌────────────────────────────────┐
│ 浏览                           │
├────────────────────────────────┤
│ 📁 此电脑                      │
│   📁 本地磁盘（D:)            │
│     📁 Myself_Work            │
│       📁 inspiration_project  │
│         📁 sandbox-micro...   │
│           📁 agents-pro...    │ ← 选这个
│                              │
│              [选择文件夹]    │
│                              │
└────────────────────────────────┘
```

---

## ⚙️ 打开后会发生什么

### 第 1 步：导入项目（1-2 分钟）

```
Unity 会自动：
  ✓ 检测项目配置
  ✓ 扫描 Assets 文件夹
  ✓ 导入所有脚本和资源

Console 会显示：
  [大量日志输出...]
```

### 第 2 步：编译脚本（1-3 分钟）

```
Unity 编译所有 C# 脚本

Console 会显示：
  Compiling...
  ✓ Compilation successful
```

### 第 3 步：准备就绪

```
Unity Editor 完全打开，你会看到：

┌─────────────────────────────────────┐
│ File Edit Assets ... Tools Help     │ ← 菜单栏
├────────┬───────────────┬────────────┤
│ Scene  │ Inspector     │ Project    │
│        │               │            │
│ (空)   │ (属性面板)    │ (文件列表) │
│        │               │            │
├────────┴───────────────┴────────────┤
│ Console (日志输出)                  │
└─────────────────────────────────────┘

现在可以开始工作了！
```

---

## ✅ 验证项目成功打开

```
检查以下内容确认项目已正确打开：

□ Unity Editor 窗口打开
□ Project 窗口显示 Assets 文件夹
□ Console 没有红色的 ERROR
□ 能看到 Scenes 文件夹
□ 能看到 Scripts 文件夹
□ 能看到 Data 文件夹

所有 ✓ → 项目打开成功！
```

---

## 🎯 下一步：创建演示场景

项目打开后，创建第一个可玩的场景：

```
1. 在 Unity 菜单点击：
   Tools → SandboxMicroWorld → Build Demo Scene

2. 等待场景自动生成

3. 按 Play ▶️ 开始测试

4. 按 WASD 移动，鼠标转相机
```

详见：SCENE_AUTO_BUILD.md

---

## 🐛 常见问题

### Q: 打开项目时很慢，是不是卡了？

```
A: 这是正常的，第一次打开项目需要：

✓ 导入所有资源（可能 1-2 分钟）
✓ 编译脚本（可能 1-3 分钟）
✓ 生成缓存（可能几秒到 1 分钟）

总共可能 3-5 分钟

看 Console 窗口，等待编译完成
```

### Q: Console 中有红色 ERROR 是什么意思？

```
A: 可能是脚本问题

检查：
  1. 看错误信息说了什么
  2. 是否缺少依赖包
  3. 是否项目文件损坏

通常解决方法：
  • 右键 Assets 文件夹 → Reimport All
  • 重启 Unity
  • 检查 C# 代码是否有语法错误
```

### Q: 找不到项目文件夹在哪里？

```
A: 项目位置：
d:\Myself_Work\inspiration_project\
  sandbox-micro-world.worktrees\
    agents-project-startup-check   ← 这个

检查方式：
  1. 打开文件管理器
  2. 进入 D: 盘
  3. 依次打开文件夹
  4. 看是否有 ProjectSettings 文件夹
  5. 如果有，就是正确的项目文件夹
```

### Q: 项目打开后没看到 Assets 文件夹？

```
A: 这不正常，检查：

1. Project 窗口是否显示
   → 如果没有：Window → General → Project

2. Assets 文件夹在哪
   → 点击 "Assets" 文件夹图标

3. 如果还是看不到
   → 右键 Project → Reimport All
   → 重启 Unity
```

### Q: Unity 版本不对怎么办？

```
A: 如果用了错误的 Unity 版本：

看 Console 会有警告：
  "Project was created with a different 
   version of Unity..."

解决方法：
  1. 关闭项目
  2. 在 Unity Hub 中卸载当前版本
  3. 安装正确版本 6000.5.4f1
  4. 重新打开项目
```

### Q: 我想用不同的 Unity 版本打开项目可以吗？

```
A: 可以，但不推荐

✓ 相近的版本（6000.5.5）可能可以
✗ 差异大的版本（2023.x）会有问题
✗ 太旧的版本（2021.x）肯定不行

最好用同样的版本 6000.5.4f1
```

---

## 📋 打开项目前检查清单

- [ ] 已安装 Unity 6000.5.4f1
- [ ] 打开了 Unity Hub
- [ ] 找到了项目文件夹位置
- [ ] 创建了必需的 Tags（可选，后续会用到）
- [ ] 磁盘空间充足（至少 5 GB 可用）

---

## 🎉 打开后立即可做的事

```
项目打开成功后，你可以：

1. 创建演示场景
   Tools → SandboxMicroWorld → Build Demo Scene

2. 查看项目结构
   在 Project 窗口浏览 Assets 文件夹

3. 查看脚本代码
   双击任何 .cs 文件在 VS Code 打开

4. 查看数据配置
   打开 Assets/Data 中的 JSON 文件

5. 按 Play 测试
   如果已创建场景
```

---

## 🚀 完整流程总结

```
1. 打开 Unity Hub
2. 点击"添加项目"
3. 选择项目文件夹
4. 等待项目打开（3-5 分钟）
5. 看到 Unity Editor 界面
6. Tools → Build Demo Scene
7. Press Play!
```

---

准备好了吗？现在就打开项目吧！ 🚀

