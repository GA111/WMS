# WMS 仓库管理系统

基于 C# / WPF (.NET Framework 4.7.2) 的仓库管理系统，采用 MVVM 架构、Entity Framework 6（Code First from Database），数据库为 SQL Server（WMS_DB）。

## 功能

- 用户登录（账号 + 密码 + 角色三重校验）
- 商品、入库、出库、盘点等仓库业务管理

## 环境要求

- Visual Studio 2022（.NET Framework 4.7.2 目标包）
- SQL Server（连接串在 `App.config` 的 `cmsModel` 节点，默认 `.\SQLEXPRESS`）
- NuGet 还原依赖：MahApps.Metro、MVVM Light、EntityFramework 6.2.0 等

## 本地运行

1. 用 Visual Studio 打开 `WMS.sln`
2. 还原 NuGet 包（工具 → NuGet 包管理器 → 还原）
3. 按实际数据库实例修改 `App.config` 中的连接串
4. F5 运行
