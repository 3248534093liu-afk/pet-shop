# Pet Shop · 宠物桌宠定制工坊

用一张猫狗照片，做一只陪你敲键盘的 Windows 桌宠。你打字时，它伸爪拍键。轻点脑袋，它会眯眼冒爱心。离开电脑几分钟，它就趴下睡觉。

> **项目来源**　Pet Shop 的桌宠创意和键鼠互动设计取自 [ayangweb/BongoCat](https://github.com/ayangweb/BongoCat)。感谢原作者的分享！可以从 [BongoCat 中文自述](https://github.com/ayangweb/BongoCat/blob/master/README.zh-CN.md) 了解原作。

| 跟着你按 W | 轻点摸头 | 空闲打盹 |
| :---: | :---: | :---: |
| ![橘白猫胖胖用爪子按下 W 键](docs/images/pangpang-new.png) | ![胖胖眯眼，头顶冒出爱心](docs/images/pangpang-love.png) | ![胖胖趴在桌沿睡觉](docs/images/pangpang-sleep.png) |

第一只桌宠叫**胖胖**。它的白鼻梁、嘴边一高一低的两块橘斑和一双白手套，都是从照片里挑出来的特征。给自己的宠物做桌宠时，也可以从这几个最容易认出来的细节开始。

## 选一个接近的轮廓

下面的图片都由程序实际渲染。点击造型名称即可查看对应配置。选好轮廓后，还能单独调整眼睛、耳朵、面部斑纹、爪尖和尾巴。

| [布偶](assets/breeds/ragdoll.json) | [折耳](assets/breeds/fold.json) | [英短](assets/breeds/british.json) | [暹罗](assets/breeds/siamese.json) |
| :---: | :---: | :---: | :---: |
| ![蓝眼长毛布偶](docs/images/ragdoll.png) | ![粉鼻白色折耳猫](docs/images/fold.png) | ![铜眼蓝灰英短](docs/images/british.png) | ![蓝眼深色面罩暹罗](docs/images/siamese.png) |
| **[柯基](assets/breeds/corgi.json)** | **[柴犬](assets/breeds/shiba.json)** | **[金毛](assets/breeds/golden.json)** | **[玩具贵宾](assets/breeds/poodle.json)** |
| ![大立耳柯基](docs/images/corgi.png) | ![浅色眉斑卷尾黑柴](docs/images/shiba.png) | ![长垂耳金毛](docs/images/golden.png) | ![深灰卷毛贵宾](docs/images/poodle.png) |

还可以从[胖胖的经典造型](assets/example.json)或[黑猫、奶牛猫、三花猫的花纹示例](assets/patterns)开始。完整参数和改稿流程见 [SKILL.md](SKILL.md)。

## 用 Codex 制作第一只桌宠

制作端需要 **64 位 Windows 桌面环境**、支持看图的 Codex、Python 3.9 或更高版本，以及 .NET Framework 4.x 的 C# 编译器 `csc.exe`。

1. 下载并解压仓库，把包含 `SKILL.md` 的文件夹命名为 `pet-shop`。如果已安装旧版，先备份。
2. 将文件夹放入 `%USERPROFILE%\.codex\skills`，确认入口为 `%USERPROFILE%\.codex\skills\pet-shop\SKILL.md`。
3. 新建 Codex 对话，附上一张清晰的正脸照。若爪子或尾巴有特别花纹，再补一张全身照。可以直接这样说：

> 用 `$pet-shop` 给豆包做一只 Windows 桌宠。保留画面左侧的黑眼斑、粉鼻子和白爪子。先给我看待机、摸头和睡觉的效果，确认后再打包。

Codex 看图后会选择模板并调整花纹。Python 脚本读取配置，在本地编译 C# 程序、测试动作并生成 ZIP。交付前请对照原照，尤其检查左右方向和缩小后的五官。

## 不用照片，先试跑一个示例

在仓库根目录打开 PowerShell，执行以下命令。输出目录必须尚未存在，重复试跑可以把 `demo` 换成 `demo2`。

```powershell
python scripts/build.py assets/breeds/corgi.json work/demo
```

自测会短暂打开窗口。成功后在 `work/demo` 查看预览图和 `qa.txt`。只需将对应的 `DesktopPet-*.zip` 交给使用者。对方在 Windows 上解压后双击 `DesktopPet.exe` 即可，无需安装 Codex 或 Python。

## 桌面操作

| 操作 | 效果 |
| --- | --- |
| 移动鼠标、点击或打字 | 画面左侧的爪子握鼠标，右侧的爪子敲键盘，组合键同时高亮 |
| 轻点头部、按住拖动 | 摸头互动、移动位置 |
| 滚动滚轮 | 调整大小，也可以在右键菜单精确输入宽度 |
| 右键单击 | 调整不透明度、置顶、锁定位置、开关互动或退出 |
| 默认空闲 3 分钟 | 桌宠睡着，操作键鼠后醒来。休眠时间可调 |

## 隐私与来源

- **键盘显示提醒**　桌宠运行时会读取按键状态和鼠标位置，并在画面上显示按键。输入密码、录屏或共享屏幕前，请先暂停键鼠反应或退出。桌宠只保存偏好设置，不保存键入历史。
- **照片与交付**　仅使用有权用于定制的照片。不要向仓库提交原照、订单资料或凭据。生成的 EXE 未签名，遇到系统提示请核实来源，保留安全保护。
- **实现与致谢**　原作 [BongoCat](https://github.com/ayangweb/BongoCat/blob/master/README.zh-CN.md) 使用 Live2D。Pet Shop 用独立的 [C# 绘制模板](assets/Pet.cs) 和 [Python 构建脚本](scripts/build.py) 制作 Windows 桌宠，未打包原作的 Live2D 模型。原作当前许可见 [BongoCat LICENSE](https://github.com/ayangweb/BongoCat/blob/master/LICENSE)。本仓库另保留了早期参考压缩包 `bongo-cat-next-main.zip` 随附的 [MIT 声明](assets/LICENSE.txt)。
