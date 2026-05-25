# Legend of the Warrior - 项目架构文档

## 项目概述

**Legend of the Warrior（勇士传说）** 是一款基于 Unity 引擎开发的 **2D 横版动作冒险游戏**。玩家操控一名勇士在森林等场景中与敌人战斗，通过传送点切换场景，在存档点保存进度，具有完整的战斗、AI、存档、场景过渡等核心系统。

- **引擎**: Unity (使用 URP 渲染管线)
- **编程语言**: C#
- **输入系统**: Unity New Input System
- **场景管理**: Unity Addressables
- **动画**: DOTween + Unity Animator
- **相机**: Cinemachine (Confiner2D + ImpulseSource)

---

## 项目目录结构

```
Legend_of_the_Warrior/
├── Assets/
│   ├── AddressableAssetsData/       # Addressable 资源管理配置
│   │   ├── AssetGroups/             # 资源分组（Scenes, Enemies）
│   │   ├── AssetGroupTemplates/     # 资源组模板
│   │   └── DataBuilders/           # 构建脚本（Fast/Packed/Virtual 模式）
│   │
│   ├── All Assets/                  # 美术资源素材
│   │   ├── Legacy-Fantasy - High Forest 2.3/  # 森林主题素材
│   │   │   ├── Assets/              # 建筑、岩石、树木等
│   │   │   ├── Background/          # 背景图
│   │   │   ├── Character/           # 角色动画帧（Idle/Run/Jump/Attack/Dead）
│   │   │   ├── HUD/                 # UI 元素
│   │   │   ├── Mob/                 # 怪物素材（Boar/Snail/Small Bee）
│   │   │   └── Trees/               # 树木素材
│   │   └── generic_char_v0.2/       # 通用角色素材（多色变体）
│   │
│   ├── Animations/                  # 动画控制器和动画剪辑
│   │   ├── Player/                  # 玩家动画状态机
│   │   ├── Enemies/                 # 敌人动画（Boar/Snail）
│   │   └── UI/                      # UI 动画
│   │
│   ├── Audio/                       # 音频资源
│   │   ├── Casual Game Sounds U6/   # 游戏音效
│   │   └── FREE CASUAL MUSIC PACK/  # 背景音乐
│   │
│   ├── DataSO/                      # ScriptableObject 数据资产
│   │   ├── Events/                  # 事件通道 SO 资产
│   │   └── Game Scenes/             # 场景定义 SO 资产
│   │
│   ├── Fonts/                       # 字体资源
│   │
│   ├── Prefabs/                     # 预制体
│   │
│   ├── Resources/                   # 运行时加载资源
│   │
│   ├── Scenes/                      # 游戏场景
│   │   └── Forest/                  # 森林关卡场景
│   │
│   ├── Scripts/                     # 【核心】游戏逻辑脚本
│   │   ├── Audio/                   # 音频系统
│   │   ├── Enemy/                   # 敌人 AI 系统
│   │   ├── General/                 # 通用组件
│   │   ├── Player/                  # 玩家系统
│   │   ├── Save Load/               # 存档系统
│   │   ├── ScriptableObject/        # 事件通道定义
│   │   ├── Transition/              # 场景过渡系统
│   │   ├── UI/                      # UI 系统
│   │   └── Utilities/               # 工具类
│   │
│   ├── Settings/                    # 项目设置
│   │   ├── Audio Mixer/             # 音频混合器
│   │   ├── Input System/            # 输入系统配置
│   │   ├── Physics Material/        # 物理材质
│   │   └── Scenes/                  # 场景设置
│   │
│   ├── Tilemap/                     # 瓦片地图资源
│   │   ├── Palettes/                # 调色板
│   │   └── Tiles/                   # 瓦片（Animated/Rule Tiles）
│   │
│   ├── URP/                         # 通用渲染管线资源
│   │
│   ├── M Studio/                    # 编辑器扩展（层级窗口着色）
│   ├── Plugins/                     # 第三方插件
│   │   └── Demigiant/DOTween/       # DOTween 动画插件
│   └── TextMesh Pro/                # 文本渲染组件
│
├── ProjectSettings/                 # Unity 项目设置
├── Packages/                        # Unity 包管理
├── Library/                         # Unity 自动生成缓存
├── Logs/                            # 日志
├── UserSettings/                    # 用户设置
│
├── Assembly-CSharp.csproj           # 主程序集项目文件
├── Assembly-CSharp-Editor.csproj    # 编辑器程序集项目文件
└── Legend_of_the_Warrior.sln        # 解决方案文件
```

---

## 核心系统架构

### 架构总览

项目采用 **ScriptableObject 事件总线** 作为核心架构模式，各系统通过事件通道（Event Channel）进行解耦通信，辅以状态模式（State Pattern）、观察者模式（Observer）、单例模式（Singleton）等设计模式。

```
┌──────────────┐     ┌──────────────────────┐     ┌──────────────┐
│  玩家系统     │────>│ ScriptableObject 事件 │<────│  敌人 AI     │
│ PlayerController│    │      总线系统        │     │ Enemy + State│
└──────────────┘     └──────────────────────┘     └──────────────┘
                            │         │
                     ┌──────┘         └──────┐
                     ▼                       ▼
              ┌──────────────┐      ┌──────────────┐
              │  UI 系统      │      │  音频系统    │
              │ UIManager     │      │ AudioManager │
              └──────────────┘      └──────────────┘
                     │
              ┌──────┴──────┐
              ▼             ▼
       ┌────────────┐ ┌────────────┐
       │ 存档系统    │ │ 场景过渡   │
       │ DataManager│ │ SceneLoader│
       └────────────┘ └────────────┘
```

---

### 1. ScriptableObject 事件系统（架构核心）

项目使用 **ScriptableObject 事件通道模式** 实现系统间完全解耦。每个事件类型是一个 SO 资产，持有 `UnityAction` 委托。生产者调用 `RaiseEvent()`，消费者在 `OnEnable`/`OnDisable` 中订阅/取消。

| 事件通道类 | 参数类型 | 用途 |
|---|---|---|
| `VoidEventSo` | 无参数 | 新游戏、存档、读档、游戏结束、相机震动、场景加载完成 |
| `CharacterEventSO` | `Character` | 角色血量变化通知 |
| `SceneLoadEventSO` | `GameSceneSO, Vector3, bool` | 场景加载请求（场景数据、出生点、是否淡入淡出） |
| `FadeEventSO` | `Color, float, bool` | 屏幕淡入淡出命令 |
| `PlayAudioEventSO` | `AudioClip` | 音频播放请求（BGM/SFX） |

**工作流程示例：**
```
AudioDefination.PlayAudioClip()
  → PlayAudioEventSO.RaiseEvent(AudioClip)
    → AudioManager.OnFXEvent / OnBGMEvent
      → AudioSource.Play()
```

---

### 2. 敌人 AI — 状态机架构

敌人系统采用 **State 设计模式** 实现有限状态机。

**类层次结构：**
```
BaseState (抽象类)
├── BoarPatrolState     — 野猪巡逻状态
├── SnailPatrolState    — 蜗牛巡逻状态
├── BaseChaseState      — 通用追击状态（野猪使用）
└── SnailChaseState     — 蜗牛专用追击状态（壳防御）

Enemy (基类 : MonoBehaviour)
├── Boar : Enemy        — 野猪敌人
└── Snail : Enemy       — 蜗牛敌人
```

**状态转换图：**
```
┌─────────┐   发现玩家    ┌─────────┐
│  Patrol  │─────────────>│  Chase   │
│  巡逻    │<─────────────│  追击    │
└─────────┘   丢失玩家    └─────────┘
```

**行为差异：**
- **野猪 (Boar)**：巡逻时左右行走，遇墙/悬崖等待后转向；追击时加速奔跑。
- **蜗牛 (Snail)**：巡逻行为相同；追击时缩壳进入**无敌状态**（`isSnail = true` 使无敌计时器不递减），动画播放 "hurt" 状态表示缩壳。

**玩家检测机制：** 使用 `Physics2D.BoxCast` 向面朝方向投射检测盒，检测 `attackLayer` 上的玩家。

---

### 3. 玩家系统

**核心组件：**

| 组件 | 职责 |
|---|---|
| `PlayerController` | 主控制器：移动、跳跃、攻击、滑铲、受伤、死亡 |
| `PlayerAnimation` | 驱动 Animator 参数（速度、地面检测、攻击、滑铲等） |
| `PlayerInputController` | Unity Input System 自动生成的输入类 |
| `Sign` | 交互系统：检测可交互物体，按键触发交互 |
| `PhysicsCheck` | 物理检测：地面、左右墙壁碰撞检测 |

**操作按键：**
| 按键 | 动作 |
|---|---|
| WASD / 方向键 | 移动 |
| Space | 跳跃 |
| J | 攻击 |
| Left Shift | 滑铲（消耗体力） |
| E | 交互（开箱子/存档/传送） |

**体力系统：**
- 滑铲消耗体力值（`currentPower -= powerValue`）
- 体力在非滑铲状态下自动回复（`PlayerStatBar.Update()` 中实现）
- UI 体力条实时同步

---

### 4. 战斗系统

**伤害传递流程：**
```
攻击动画 → 激活子物体 Attack 组件（武器碰撞体）
  → OnTriggerStay2D 检测碰撞
    → Character.TakeDamage(Attack)
      → 扣血 + 触发无敌帧
      → 触发 OnTakeDamage 事件 → 击退 + 受伤动画
      → 若血量 ≤ 0 → 触发 OnDie 事件 → 死亡动画
      → 触发 OnHealthChange 事件 → UI 更新血条
```

**通用组件：**
- `Character`：血量管理、受伤、死亡、无敌帧，玩家和敌人共用
- `Attack`：伤害输出组件，挂在武器碰撞体上
- `PhysicsCheck`：地面和墙壁检测，玩家和敌人共用

---

### 5. 场景过渡系统

使用 **Unity Addressables** 异步加载/卸载场景，实现无缝场景切换。

**过渡流程：**
```
玩家与 TeleportPoint 交互
  → SceneLoadEventSO.RaiseLoadRequestEvent()
    → SceneLoader.OnLoadRequestEvent()
      → 屏幕淡出（FadeEventSO → FadeCanvas + DOTween）
        → 卸载当前场景（Addressables.UnloadSceneAsync）
          → 停用玩家
          → 加载新场景（Addressables.LoadSceneAsync, Additive）
            → 定位玩家到出生点
            → 屏幕淡入
              → 触发 afterSceneLoadedEvent
                → CameraControl 更新相机边界
                → PlayerController 重新启用输入
```

**关键组件：**
- `SceneLoader`：场景管理中枢，实现 `ISaveable`
- `TeleportPoint`：传送门，实现 `IInteractable`
- `CameraControl`：Cinemachine 相机边界管理和震动效果
- `FadeCanvas`：屏幕淡入淡出 UI

---

### 6. 存档系统

采用 **接口驱动** 的存档架构，支持多对象序列化。

**架构组件：**
| 组件 | 职责 |
|---|---|
| `ISaveable` | 存档接口，定义 `GetSaveData` / `LoadData` |
| `DataDefinition` | 为每个可存档对象分配唯一 GUID |
| `Data` | 数据容器，包含位置字典、浮点字典、布尔字典、场景 JSON |
| `DataManager` | 单例，管理注册列表，协调存/读流程 |
| `SaveLoad` | 游戏中的存档点（类似篝火），实现 `IInteractable` |

**存档流程：**
```
玩家与 SaveLoad 交互
  → saveGameEvent.RaiseEvent()
    → DataManager.Save()
      → 遍历所有 ISaveable 对象
        → Character: 保存位置和血量
        → SceneLoader: 保存当前场景（JSON 序列化）
      → 写入 Data 对象（内存存储）
```

**已实现存档的对象：** `Character`（位置+血量）、`SceneLoader`（当前场景）
**未实现存档：** `Chest`（宝箱开启状态，代码已注释）

---

### 7. 音频系统

采用事件驱动的集中式音频管理。

**架构：**
```
AudioDefination（挂载在任意发声物体上）
  → PlayAudioEventSO.RaiseEvent(AudioClip)
    → AudioManager（集中管理）
      → BGMSource.Play() 或 FXSource.Play()
```

- BGM 和 SFX 使用独立的事件通道和 AudioSource
- `AudioDefination` 支持 `playOnEnable` 自动播放

---

### 8. UI 系统

| 组件 | 职责 |
|---|---|
| `UIManager` | 总管理：监听血量、场景切换、游戏结束、读档事件 |
| `PlayerStatBar` | 血条（带延迟衰减效果）和体力条 |
| `FadeCanvas` | 屏幕淡入淡出（DOTween） |
| `Menu` | 主菜单：新游戏、退出 |

**血条延迟效果：** 实际血量减少后，延迟血条缓慢下降，提供视觉反馈。

---

## 设计模式汇总

| 模式 | 应用位置 | 说明 |
|---|---|---|
| **ScriptableObject 事件总线** | 全局通信 | SO 资产作为类型化事件通道，解耦生产者和消费者 |
| **状态模式 (State)** | 敌人 AI | `BaseState` 抽象类 + 具体状态类，`Enemy` 作为上下文 |
| **模板方法 (Template Method)** | `Enemy.Init()` | 基类 `Awake` 调用虚方法 `Init`，子类自定义初始化 |
| **单例 (Singleton)** | `DataManager` | 经典单例 + 重复销毁 |
| **观察者 (Observer)** | `Character` 事件 | UnityEvent 用于受伤/死亡/血量变化通知 |
| **接口多态** | `IInteractable` / `ISaveable` | 不同对象通过统一接口参与交互和存档 |
| **StateMachineBehaviour** | 动画状态桥接 | `AttachFinish`/`HurtAnimation`/`SlidingFinish` 等在动画状态进入/退出时设置标志 |

---

## 第三方依赖

| 依赖 | 用途 |
|---|---|
| **DOTween** | UI 动画（淡入淡出） |
| **Cinemachine** | 相机跟随、边界限制、震动效果 |
| **Unity Addressables** | 场景异步加载/卸载 |
| **Unity New Input System** | 玩家输入处理 |
| **TextMesh Pro** | 文本渲染 |
| **URP (Universal Render Pipeline)** | 渲染管线 |

---

## 已知备注

1. 代码中 "Attach" 实为 "Attack"（攻击）的翻译误用，`AttachFinish` 即攻击动画结束回调。
2. `DataManager` 的存档数据仅保存在内存中，无磁盘持久化 I/O。
3. `Sign` 组件独立创建了 `PlayerInputController` 实例，与 `PlayerController` 的输入实例并行存在。
4. `Chest` 的 `ISaveable` 实现已注释，宝箱状态不跨会话保存。
