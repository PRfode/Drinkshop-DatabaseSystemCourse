## notice
注意：

> 本项目是在Windows环境下使用 `.NET 9.0` 开发的WinForms应用程序，使用Oracle SQL作为数据库。请仔细核对.csproj中的版本信息。

> 请确保你已经安装了Oracle服务端/客户端，并配置好相关的环境变量（包括 `DatabaseHelper.cs` 中的连接字符串）。

> 请确保你已经安装了 `SunnyUI` 和 `Oracle.ManagedDataAccess` 组件，并配置好相关的引用。

## use
使用Nuget或 `dotnet add package` 安装要求的组件。（项目里应该已经自带了对应版本的组件）

正确设置 `DatabaseHelper.cs` 中的连接字符串。

使用sql中的 `initDatabase.sql` 脚本初始化数据库。

使用 `dotnet run --project + 相对路径.csproj` 或对应的运行按钮编译并运行项目。