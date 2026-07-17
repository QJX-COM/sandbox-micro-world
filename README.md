# 沙盒微世界 — Sandbox Micro World

一款微信沙盒模拟游戏（中世纪 × 科幻 3D 叙事 RPG）

## 📁 项目目录说明

```
SandboxMicroWorld/
│
├── Assets/                          ← 🎮 Unity 资源目录（核心工作区）
│   ├── Scenes/                      ←   场景文件
│   ├── Models/                      ←   模型文件（GLB）
│   │   ├── Buildings/               ←   建筑（房子、酒馆、教堂等）
│   │   ├── Props/                   ←   道具（木箱、武器、火把等）
│   │   ├── NPCs/                    ←   角色（玩家、NPC、怪物）
│   │   └── Environment/             ←   环境（树木、石头、路面）
│   ├── Materials/                   ←   材质（颜色/纹理）
│   ├── Textures/                    ←   贴图（图片文件）
│   ├── Animations/                  ←   动画文件
│   ├── Audio/                       ←   音效/音乐
│   ├── UI/                          ←   UI 素材
│   │   └── Portraits/               ←   NPC 立绘（PNG）
│   ├── Prefabs/                     ←   预制体（可复用的物体模板）
│   └── Scripts/                     ←   代码（程序员管理）
│
├── RawAssets/                       ← 📦 朋友的 .blend 原文件存档
├── Documents/                       ← 📋 项目设计文档
├── _CocosBackup/                    ← 🗑️ 旧 Cocos 文件（可删除）
│
├── Packages/                        ← ⚙️ Unity 包配置（自动）
├── ProjectSettings/                 ← ⚙️ Unity 项目设置（自动）
├── UserSettings/                    ← ⚙️ Unity 用户设置（自动）
├── Library/                         ← ⚙️ Unity 缓存（自动，可删）
├── Logs/                            ← ⚙️ Unity 日志（自动，可删）
└── Temp/                            ← ⚙️ Unity 临时文件（自动，可删）
```

## 👥 团队分工

| 角色 | 人 | 主要工作区 |
|------|----|-----------|
| 🛡️ 统筹者 | 你 | Assets/Scenes + Assets/UI/Portraits + RawAssets + Documents |
| 🎨 3D 美术师 | 朋友 | RawAssets（交付 .blend） |
| 💻 程序员 | 程序员 | Assets/Scripts + 通用素材采购 |
| 📝 策划师 | 策划师 | Documents/ |

## 🚀 当前状态

项目启动中，详见 Documents/ 下的设计文档。
