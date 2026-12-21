# Pet Shop · 宠物桌宠定制工坊

把一张猫狗照片做成可跟随键鼠动作的 Windows 桌宠。Codex 根据照片选择造型、配置花纹，Python 调用本地 C# 编译器生成程序并运行自测。

## 安装

需要 64 位 Windows 桌面环境、Python 3.9 及以上、.NET Framework 4.x 的 csc.exe 和支持看图的 Codex。
下载仓库并解压，将含有 SKILL.md 的目录命名为 pet-shop，放入 `%USERPROFILE%\.codex\skills`。若已安装旧版，先保留备份。新建对话并附上有权使用的照片。

> 用 $pet-shop 给豆包做桌宠。保留左眼黑斑和白爪，检查待机、摸头和睡觉的画面，再打包。

## 模板

布偶、折耳、英短、暹罗、柯基、柴犬、金毛、贵宾在 [assets/breeds](assets/breeds)。另有经典猫、通用垂耳狗和三种[花色示例](assets/patterns)。模型参数见 [SKILL.md](SKILL.md)。

## 本地试跑

从仓库根目录运行以下 PowerShell 命令。使用尚不存在的输出目录。

```powershell
python scripts/build.py assets/breeds/corgi.json work/demo
```

自测时会短暂打开窗口。成功后可在 work/demo 查看预览、qa.txt 和桌宠 ZIP。每单使用独立匿名编号，按照片核对左右、眼斑和爪色。只交付对应的 DesktopPet-*.zip。

## 隐私和使用提示

不要提交照片、订单资料或凭据。生成的程序未签名，运行时会读取并显示键鼠状态，输入密码或共享屏幕前请暂停联动或退出。程序只保存偏好设置，不保存键入历史。

保留了参考项目的[许可声明](assets/LICENSE.txt)。
