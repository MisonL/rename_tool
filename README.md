# RenameTool

## 项目简介
RenameTool 是一个使用 .NET 构建的 Windows 静默计算机名修改工具，内部调用 Win32 API `SetComputerNameExW` 同步更新 NetBIOS 与 DNS 主机名，适用于需要无界面、批量化部署的场景。

## 环境要求
- Windows 10 及以上版本（最低 10.0.19041）。
- .NET 9 SDK（项目针对 `net9.0-windows10.0.19041.0`）。
- 以管理员权限运行可执行文件，否则系统将拒绝修改计算机名。

## 构建步骤
```bash
dotnet build D:\code\rename_tool\RenameTool.sln
```

## 使用方式
### 直接指定计算机名
```powershell
RenameTool.exe --name NEW-HOSTNAME
```

### 使用配置文件
1. 在程序同目录创建 `config.ini`：
   ```ini
   computer_name=NEW-HOSTNAME
   ```
2. 运行可执行文件：
   ```powershell
   RenameTool.exe
   ```

也可以通过 `--config <路径>` 指定自定义配置文件。

### 启用调试日志
```powershell
RenameTool.exe --name NEW-HOSTNAME --debug
```

开启调试模式后，程序会在当前目录生成 `rename_tool_debug.log`，包含详细流程与错误信息，同时将日志同步输出至标准错误。

## 返回码说明
- `0`：修改成功（重启后生效）。
- `1`：程序出现未处理异常。
- `2`：参数错误或请求帮助信息。
- `3`：未提供计算机名。
- `4`：计算机名校验失败。
- `5`：调用 Win32 API 修改失败。

## 测试
```bash
dotnet test D:\code\rename_tool\RenameTool.sln
```

测试覆盖参数解析、配置读取、名称校验与调试参数逻辑。实际应用时可在测试环境中运行并使用 `hostname` 命令确认修改结果。

## 发布
### 自包含版本
```bash
dotnet publish D:\code\rename_tool\RenameTool\RenameTool.csproj -c Release -r win-x64 --self-contained true -o D:\code\rename_tool\publish\win-x64
```

### 单文件精简版本
```bash
dotnet publish D:\code\rename_tool\RenameTool\RenameTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishTrimmed=true -p:TrimMode=partial -p:EnableCompressionInSingleFile=true -o D:\code\rename_tool\publish\win-x64-single
```

生成的单文件 `RenameTool.exe` 位于 `publish\win-x64-single`，可直接分发到无 .NET 运行时的 Windows x64 设备。
