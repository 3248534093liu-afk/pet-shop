# Pet Shop · 宠物桌宠定制工坊

用一张猫狗照片，做一只陪你敲键盘的 Windows 桌宠。你打字时，它伸爪拍键。轻点脑袋，它会眯眼冒爱心。离开电脑几分钟，它就趴下睡觉。

> **项目来源**　Pet Shop 的桌宠创意和键鼠互动设计取自 [ayangweb/BongoCat](https://github.com/ayangweb/BongoCat)。感谢原作者的分享！可以从 [BongoCat 中文自述](https://github.com/ayangweb/BongoCat/blob/master/README.zh-CN.md) 了解原作。

| 跟着你按 W | 轻点摸头 | 空闲打盹 |
| :---: | :---: | :---: |
| ![橘白猫胖胖用爪子按下 W 键](docs/images/pangpang-new.png) | ![胖胖眯眼，头顶冒出爱心](docs/images/pangpang-love.png) | ![胖胖趴在桌沿睡觉](docs/images/pangpang-sleep.png) |

第一只桌宠叫**胖胖**。它的白鼻梁、嘴边一高一低的两块橘斑和一双白手套，都是从照片里挑出来的特征。给自己的宠物做桌宠时，也可以从这几个最容易认出来的细节开始。

## 从真实照片到桌宠

左边是参考照片，右边是程序实际渲染的桌宠。点击照片可查看高清原图和作者信息，点击品种名可打开对应的造型配置。

### 猫咪

| 参考照片 | 桌宠效果 |
| :---: | :---: |
| <a href="https://commons.wikimedia.org/wiki/File%3ARagdoll_Cat_Face.jpg"><img src="docs/photos/ragdoll.png" height="175" alt="布偶猫参考照片"></a><br>摄影 · BigBlobfish | <img src="docs/images/ragdoll.png" width="320" alt="布偶猫桌宠"><br>**[布偶猫](assets/breeds/ragdoll.json)** · 蓝眼睛、浅灰耳尖和蓬松的脸颊 |
| <a href="https://commons.wikimedia.org/wiki/File%3AScottishfold-white-yuki.jpg"><img src="docs/photos/fold.png" height="175" alt="苏格兰折耳猫参考照片"></a><br>摄影 · Hiroaki Kikuchi | <img src="docs/images/fold.png" width="320" alt="苏格兰折耳猫桌宠"><br>**[苏格兰折耳猫](assets/breeds/fold.json)** · 向前折的小耳朵、白毛和粉鼻子 |
| <a href="https://commons.wikimedia.org/wiki/File%3AGrey_cat_looking_up_at_camera.jpg"><img src="docs/photos/british.png" height="175" alt="英国短毛猫参考照片"></a><br>摄影 · Aleenamustlive | <img src="docs/images/british.png" width="320" alt="英国短毛猫桌宠"><br>**[英国短毛猫](assets/breeds/british.json)** · 圆脸、蓝灰短毛和铜色眼睛 |
| <a href="https://commons.wikimedia.org/wiki/File%3ASiamese_cat_HD.jpg"><img src="docs/photos/siamese.png" height="175" alt="暹罗猫参考照片"></a><br>摄影 · Aquinassixthway | <img src="docs/images/siamese.png" width="320" alt="暹罗猫桌宠"><br>**[暹罗猫](assets/breeds/siamese.json)** · 亮蓝眼睛、深色面罩和深色爪子 |

### 狗狗

| 参考照片 | 桌宠效果 |
| :---: | :---: |
| <a href="https://commons.wikimedia.org/wiki/File%3AWelsh_corgi_Pembroke.jpg"><img src="docs/photos/corgi.png" height="175" alt="柯基参考照片"></a><br>摄影 · Juliettequoiquilarrive | <img src="docs/images/corgi.png" width="320" alt="柯基桌宠"><br>**[柯基](assets/breeds/corgi.json)** · 宽大的立耳、白鼻线和白袜子 |
| <a href="https://commons.wikimedia.org/wiki/File%3A%E6%97%A5%E6%9C%AC%E9%BB%91%E6%9F%B4%E7%8A%AC.jpg"><img src="docs/photos/shiba.png" height="175" alt="黑柴参考照片"></a><br>摄影 · Mike0147 | <img src="docs/images/shiba.png" width="320" alt="黑柴桌宠"><br>**[黑柴](assets/breeds/shiba.json)** · 两点浅眉、黑额头和白脸颊 |
| <a href="https://commons.wikimedia.org/wiki/File%3AGolden_Retriever_adult.jpg"><img src="docs/photos/golden.png" height="175" alt="金毛参考照片"></a><br>摄影 · Johan Spaedtke | <img src="docs/images/golden.png" width="320" alt="金毛桌宠"><br>**[金毛](assets/breeds/golden.json)** · 奶油色长毛和深一度的垂耳 |
| <a href="https://commons.wikimedia.org/wiki/File%3APoodle_toy.png"><img src="docs/photos/poodle.png" height="175" alt="玩具贵宾参考照片"></a><br>摄影 · AnGomPe | <img src="docs/images/poodle.png" width="320" alt="玩具贵宾桌宠"><br>**[玩具贵宾](assets/breeds/poodle.json)** · 深灰卷毛、蓬松耳朵和浅色嘴边毛 |

以上 8 张照片来自 Wikimedia Commons，均以 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) 发布。照片中看不到的尾巴和肉垫按模板补全，制作时可以根据全身照调整。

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
