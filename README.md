# 新能源汽车三维互动教学系统

单文件离线教学系统（3D 整车 + 2D 系统详图 + 专题/实训/考核），含 Windows 启动器与安卓 App 工程。

## 目录结构

| 路径 | 说明 |
| --- | --- |
| `新能源汽车三维互动教学系统.html` | 核心系统，单文件离线，手机/电脑浏览器直接打开 |
| `android-project/` | 安卓 WebView 壳工程（assets 内嵌同一份网页），Android Studio 打开 Build 即出 APK |
| `tools/Launcher.cs` | Windows 启动器源码，csc 编译内嵌网页出 exe |
| `教师使用说明.html` | 教师指南（打印版） |
| `docs/` | 实践报告（md/docx/pdf） |

## 版本管理约定

- 三端统一版本号；网页首页"版本说明"同步更新。
- 安卓：`versionCode` 整数每次 +1（覆盖安装依据），`versionName` 显示版本随意。
- 更新流程：改核心 HTML → 同步到 `android-project/app/src/main/assets/nev-teaching.html` → 提交。
- 提交信息建议：`feat: …` 新功能 / `fix: …` 修复 / `docs: …` 文档 / `release: vX.Y` 发版。

## 构建

- 安卓：Android Studio 打开 `android-project` → Build APK(s)（详见 `android-project/打包说明.md`）。
- exe：`csc /target:winexe /resource:网页,nev.html /out:启动器.exe tools/Launcher.cs`（资源名 nev.html）。
