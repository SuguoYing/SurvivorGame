# Dungeon Survivor - 地牢幸存者

一款基于 Unity 开发的 2D 生存 Roguelike 游戏，玩家需要在地牢中对抗源源不断的敌人，收集经验升级，获取各种能力，尽可能长时间地生存下去。

---

## 🎮 游戏特色

### 核心玩法
- **生存挑战**：面对源源不断的敌人浪潮，生存尽可能长的时间
- **Roguelike 元素**：每局游戏都是全新的体验，随机生成的敌人和掉落
- **能力系统**：超过 30+ 种主动、被动和进化能力，自由组合打造独特 Build
- **升级进化**：通过收集经验升级，解锁更强大的能力变体

### 能力系统
游戏拥有丰富的能力体系，分为以下几类：

| 类型 | 数量 | 说明 |
|------|------|------|
| **主动能力** | 10+ | 火球、冰碎片、闪电、回旋镖等定时释放的攻击技能 |
| **被动能力** | 12+ | 伤害提升、移速增加、生命恢复等属性加成 |
| **进化能力** | 12+ | 主动能力的强化版本，拥有更强大的效果 |
| **武器能力** | 4+ | 近战武器和法杖类基础攻击 |

### 敌人系统
- **20+ 种敌人类型**：从普通哥布林到强大的恶魔领主
- **多样化行为**：近战、远程、治疗、召唤等不同行为模式
- **动态生成**：基于波次的敌人生成系统，难度随时间递增

---

## 🏗️ 技术架构

### 系统设计

```
┌─────────────────────────────────────────────────────────────┐
│                        游戏架构                               │
├─────────────────────────────────────────────────────────────┤
│  核心系统                                                    │
│  ├── 能力系统 (Abilities) - 数据驱动 + 行为分离              │
│  ├── 敌人系统 (Enemies) - 对象池 + 行为树                    │
│  ├── 升级系统 (Upgrades) - ScriptableObject 配置             │
│  ├── 场景管理 (SceneLoad) - 异步加载 + 过渡动画              │
│  └── UI 系统 (UISystem) - 层级管理 + 动画框架                │
│                                                             │
│  工具包 (Toolkit)                                            │
│  ├── 对象池 (Pool) - 高性能对象复用                          │
│  ├── 事件系统 (EventSystem) - 解耦通信                       │
│  ├── 音频管理 (Audio) - 分层音量控制                         │
│  ├── 条件属性 (Attribute) - Inspector 条件显示               │
│  └── 单例模式 (Singleton) - 全局管理器基类                   │
└─────────────────────────────────────────────────────────────┘
```

### 关键技术特性

- **ECS Job System**：世界空间伤害文本使用并行 Job 处理，支持大量文本同时显示
- **对象池模式**：所有投射物和敌人使用对象池，避免 GC 压力
- **ScriptableObject 配置**：能力、敌人、升级等数据全部可配置化
- **事件驱动架构**：组件间通过事件通信，降低耦合度
- **自定义 Editor 工具**：敌人数据库编辑器、条件显示属性等提高开发效率

---

## 📁 项目结构

```
Assets/
├── Scripts/
│   ├── Abilities/          # 能力系统
│   │   ├── Behaviors/      # 能力行为实现
│   │   ├── Data/           # 能力数据定义
│   │   └── Manager/        # 能力管理器
│   ├── Enemies/            # 敌人系统
│   │   ├── Data/           # 敌人数据
│   │   ├── Editor/         # 自定义编辑器
│   │   └── Spawner/        # 生成系统
│   ├── Player/             # 玩家控制
│   ├── Stage/              # 关卡/地图系统
│   ├── Upgrades/           # 升级系统
│   ├── UISystem/           # UI 系统
│   └── Toolkit/            # 通用工具包
│       ├── Pool/           # 对象池
│       ├── EventSystem/    # 事件系统
│       ├── Audio/          # 音频管理
│       ├── Attribute/      # 自定义属性
│       └── SceneLoad/      # 场景加载
├── Resources/              # 运行时资源
│   ├── Abilities/          # 能力数据资源
│   ├── Enemies/            # 敌人数据资源
│   └── Upgrades/           # 升级数据资源
└── Scenes/                 # 场景文件
    ├── MainMenu.unity      # 主菜单
    ├── Lobby.unity         # 准备界面
    └── Game.unity          # 游戏主场景
```

---

## 🚀 运行项目

### 环境要求
- **Unity 版本**: 2022.3 LTS 或更高
- **渲染管线**: Built-in Render Pipeline
- **平台**: PC (Windows/Mac/Linux)

### 快速开始
1. 克隆仓库到本地
2. 使用 Unity 打开项目
3. 打开 `Scenes/MainMenu` 场景
4. 点击 Play 运行游戏

---

## 🎯 游戏截图

![alt text](image.png)
![alt text](image-1.png)
![alt text](image-2.png)
![alt text](image-3.png)

---

## 🛠️ 开发工具

### 自定义 Editor 工具

- **敌人数据库编辑器** (`Tools/Enemy Database Editor`)
  - 集中管理所有敌人数据
  - 可视化预览 Sprite 和 Prefab

- **场景加载调试** (`Tools/Scene Loading`)
  - 测试场景切换
  - 查看加载进度

### 自定义属性

项目包含多种自定义 Inspector 属性：

```csharp
// 条件显示 - 根据布尔值显示/隐藏
[Condition("enabled")]
public float value;

// 条件显示 - 根据枚举值显示/隐藏
[ConditionEnum("type", EnemyType.Boss)]
public float bossHealth;

// 条件显示 - 根据数值比较显示/隐藏
[ConditionValue("level", 10, CompareOperator.GreaterOrEqual)]
public string highLevelSkill;

// 条件显示 - 根据对象非空显示/隐藏
[ConditionObject("target")]
public float followSpeed;

// Inspector 按钮
[InspectorButton("测试方法")]
private void TestMethod() { }
```

---

## 📄 开源协议

本项目仅供学习和参考使用。

---

## 👥 开发团队

- **开发者**: SuWenBbbb
- **美术资源**: [2D Pixel Art Assets](https://0x72.itch.io/dungeontileset-ii) | [Undead Survivor Assets Pack](https://assetstore.unity.com/packages/2d/undead-survivor-assets-pack-238068)

---

## 🙏 致谢

感谢 Unity 社区提供的优秀教程和资源，以及所有开源项目的贡献者。

---

*Last Updated: 2025-01-XX*
