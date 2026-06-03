# WinLock 一键锁屏

WinLock 一键锁屏是一个面向 Windows 10/11 的轻量级锁屏工具。

打开程序后，窗口居中显示一个锁定按钮；点击后不弹确认框，直接调用 Windows 锁屏能力，效果等同于 `Win + L`，随后程序立即退出。

## 功能

- 一键锁定当前 Windows 会话
- 点击后无二次确认弹窗
- 锁屏后自动退出程序
- 支持 Debug / Release
- 支持 Any CPU / x86 / x64 构建配置

## 运行环境

- Windows 10 / Windows 11
- .NET Framework 4.7.2

## 开发环境

- Visual Studio 2022
- C# WinForms
- .NET Framework 4.7.2

## 调试

在 Visual Studio 顶部选择配置后，按 `F5` 启动调试。

推荐日常调试配置：

```text
Debug | x64
```

如果需要验证 32 位兼容性，使用：

```text
Debug | x86
```

## 构建

在 Visual Studio 中执行：

```text
生成 -> 生成解决方案
```

常用输出路径：

```text
bin\Release\wintool.exe
bin\x86\Release\wintool.exe
bin\x64\Release\wintool.exe
```

## 使用说明

1. 运行 `wintool.exe`
2. 点击窗口中央的锁定图标
3. 系统立即锁定
4. 程序自动退出

## 注意事项

- 本工具依赖 Windows 系统 API `LockWorkStation`
- 如果系统策略禁用了锁屏能力，锁屏可能不会生效
- 当前项目为 .NET Framework WinForms 项目，不使用 ClickOnce 发布作为默认分发方式
