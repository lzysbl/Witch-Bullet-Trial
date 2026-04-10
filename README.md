# 小魔女工程文件 (Unity 2D)

一个基于 Unity 的 2D 横版动作/射击练习项目，包含主角移动跳跃、三种弹道攻击、护盾技能、Boss 关卡与多场景流程。

## 项目概览

- 引擎版本: `Unity 2022.3.1f1c1`
- 主要类型: 2D 动作 + 射击
- 场景流程: `d1 -> d2 -> d4 -> d3 -> d5 -> d6 -> d7`（来自 Build Settings）
- 关键目录:
  - `Assets/Scenes/`：主要场景与脚本
  - `Assets/Scenes/scripts/`：菜单、敌人、子弹等核心脚本
  - `Assets/Wizard - 2D Character/`：角色资源与示例控制器
  - `Packages/`：Unity 包依赖
  - `ProjectSettings/`：工程配置

## 玩法与按键（来自代码）

玩家控制脚本位于 `Assets/Wizard - 2D Character/Demo/SimplePlayerController.cs`。

- 移动: `A/D` 或左右方向键（Unity Horizontal 轴）
- 跳跃: `Space` 或上方向键（Unity Jump/Vertical 轴）
- 技能:
  - `J`：攻击 1（冷却约 2.5 秒）
  - `K`：攻击 2（冷却约 3.0 秒）
  - `L`：攻击 3（冷却约 3.5 秒）
  - `Q`：护盾（持续约 2 秒，冷却约 4 秒）

敌人与关卡逻辑主要在：

- `Assets/Scenes/scripts/guaiwu.cs`：Boss 发射、受击、死亡、过关按钮
- `Assets/Scenes/scripts/bulletmove.cs`：子弹移动（直线/正弦/抛物线）与碰撞销毁
- `Assets/Scenes/scripts/怪物开盾.cs`、`mofadun.cs`：怪物护盾循环与碰撞拦截

## 依赖包

`Packages/manifest.json` 中的主要包包括：

- `com.unity.2d.animation`
- `com.unity.2d.pixel-perfect`
- `com.unity.2d.psdimporter`
- `com.unity.textmeshpro`
- `com.unity.timeline`
- `com.unity.ugui`
- `com.unity.ai.navigation`

## 本地运行

1. 使用 Unity Hub 安装并选择 `2022.3.1f1c1` 版本。
2. 在 Unity Hub 中 `Open` 本目录。
3. 打开场景 `Assets/Scenes/d1.unity`。
4. 点击 Play 运行。

## Git 上传建议（仅必要内容）

建议提交下列目录/文件：

- `Assets/`
- `Packages/`
- `ProjectSettings/`
- `.gitignore`
- `README.md`

以下内容不应提交（已在 `.gitignore` 过滤）：`Library/`, `Logs/`, `Temp/`, `UserSettings/` 以及 IDE 临时文件。

## 备注

- 项目中部分脚本类名出现乱码（如 `button开始.cs` 的类名），通常与历史文件编码有关；Unity 只要编译通过仍可运行，但后续建议统一 UTF-8 编码并重命名以提升可维护性。

## 运行发布版（Windows）

已上传一份可运行的打包版本到 `ReleasePackage/Windows/`。

- 启动文件：`ReleasePackage/Windows/2.exe`
- 保持 `2_Data/`、`MonoBleedingEdge/` 与 `2.exe` 同级，不要拆开。
