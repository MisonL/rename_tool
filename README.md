# RenameTool

> 使用 Win32 API 的 .NET 静默工具，支持参数与配置文件两种方式修改 Windows 计算机名。

## ✨ 功能亮点
- **原生 API**：调用 `SetComputerNameExW` 同步更新 NetBIOS 与 DNS 主机名。
- **静默执行**：默认无窗口、无托盘提示，适合批量部署。
- **灵活输入**：可通过命令行参数或 `config.ini` 提供目标名称。
- **调试辅助**：`--debug` 模式输出详细日志并写入同目录 `rename_tool_debug.log`。
- **多种发布**：支持自包含部署与精简单文件发布。

## ⚙️ 环境要求
| 组件 | 说明 |
| --- | --- |
| 操作系统 | Windows 10 及以上（最低 10.0.19041） |
| SDK | .NET 9 SDK（目标框架 `net9.0-windows10.0.19041.0`） |
| 权限 | 以管理员身份运行可执行文件 |

## 🚀 快速开始
```bash
dotnet build D:\code\rename_tool\RenameTool.sln
```

生成后的可执行文件位于 `RenameTool\bin\Debug\net9.0-windows10.0.19041.0\`。

## 🧭 使用指南

### 命令行参数
| 参数 | 说明 |
| --- | --- |
| `--name <计算机名>` | 直接指定新名称 |
| `--config <路径>` | 指定配置文件，默认读取程序同目录的 `config.ini` |
| `--debug` | 启用调试日志并生成 `rename_tool_debug.log` |
| `--help` | 输出使用说明 |

### 示例
```powershell
# 直接传入目标名称
RenameTool.exe --name NEW-HOSTNAME

# 读取配置文件
RenameTool.exe --config .\config.ini

# 启用调试日志
RenameTool.exe --name NEW-HOSTNAME --debug
```

### 配置文件模板
```ini
# config.ini
computer_name=NEW-HOSTNAME
```

## 📊 返回码
| 代码 | 说明 |
| --- | --- |
| `0` | 修改成功（重启后生效） |
| `1` | 程序出现未处理异常 |
| `2` | 参数错误或请求帮助信息 |
| `3` | 未提供计算机名 |
| `4` | 计算机名校验失败 |
| `5` | Win32 API 调用失败 |

## ✅ 测试
```bash
dotnet test D:\code\rename_tool\RenameTool.sln
```

测试覆盖参数解析、配置读取、名称校验与调试模式逻辑。实践中可在测试环境运行并通过 `hostname` 核实结果。

## 📦 发布

### 自包含版本
```bash
dotnet publish D:\code\rename_tool\RenameTool\RenameTool.csproj -c Release -r win-x64 --self-contained true -o D:\code\rename_tool\publish\win-x64
```

### 单文件精简版本
```bash
dotnet publish D:\code\rename_tool\RenameTool\RenameTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishTrimmed=true -p:TrimMode=partial -p:EnableCompressionInSingleFile=true -o D:\code\rename_tool\publish\win-x64-single
```

生成的单文件 `RenameTool.exe` 位于 `publish\win-x64-single`，可直接分发到无 .NET 运行时的 Windows x64 设备。

## 🗂️ 相关文档
- [CHANGELOG](CHANGELOG.md)
