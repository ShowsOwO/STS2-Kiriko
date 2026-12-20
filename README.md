# 雾子与灵狐 · KirikoMod

《杀戮尖塔 2》非官方角色模组，包含 43 张卡牌，支持简体中文和英文。灵狐的血条代表灵力，上限 30 点。灵力可以跨回合保留，用来支付部分卡牌的额外费用。

## 战斗画风预览

左侧为像素版，右侧为 Q 版。雾子举符时灵力从 3 点升到 8 点，随后花费 4 点让灵狐扑出。

![雾子与灵狐的两种战斗画风并排演示](docs/style-preview/Compare.gif)

| 画风 | 立绘 | 关键帧图集 | 战斗演示 |
| --- | --- | --- | --- |
| 像素版 | [雾子与灵狐](docs/style-preview/Kiriko-Pixel-Concept.png) | [PNG](docs/style-preview/Pixel.png) | [GIF](docs/style-preview/Pixel.gif) |
| Q 版 | [雾子与灵狐](docs/style-preview/Kiriko-Chibi-Concept.png) | [PNG](docs/style-preview/Chibi.png) | [GIF](docs/style-preview/Chibi.gif) |

[并排演示 MP4](docs/style-preview/Compare.mp4) · [Godot 预览脚本](docs/style-preview/preview.gd)

这两套画风目前仅供预览，场景和数值条由脚本模拟。v0.2.2 仍使用原有的 [2D 战斗图集](KirikoMod/images/actors)。在仓库根目录运行 `godot --headless --path docs/style-preview --script preview.gd` 可生成 96 帧并排演示图，帧率为 20 FPS。

## 当前版本

- v0.2.2 默认目标为游戏 0.115.0，依赖 STS2-RitsuLib 0.6.23。
- [安装说明和卡牌图鉴](docs/guide-zh.md) 适用于已构建的模组包。GitHub 的源码压缩包需要先编译并导出资源。

本项目为非官方同人作品，角色与相关素材权利归各自权利人所有。
