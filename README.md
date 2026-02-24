# 数据库系统实践 - 饮料点单系统
## project brief
这是 2025 年春季学期数据库系统课程的大作业个人项目，单人独立完成。

该项目粗糙地实现了一个基于Windows的WinForms应用程序，用于管理饮料点单。系统可以记录顾客的饮料点单，并提供饮料库存查询功能。系统采用了SunnyUI组件库进行前端界面的设计，并使用Oracle SQL作为后端的数据库。

该项目实现的逻辑有：
- 个人可以登录系统，输入自己的用户名和密码，并查看自己的饮料点单历史。
- 实现购物车功能。
- 实现了库存分类/查询功能。
- 实现库存为0时的点单保护功能。

## notice
注意：

> 本项目是在Windows环境下使用 `.NET 9.0` 开发的WinForms应用程序，使用Oracle SQL作为数据库。请仔细核对.csproj中的版本信息。

> 请确保你已经安装了Oracle服务端/客户端，并配置好相关的环境变量（包括 `DatabaseHelper.cs` 中的连接字符串）。

> 请确保你已经安装了 `SunnyUI` 和 `Oracle.ManagedDataAccess` 组件，并配置好相关的引用。

## how to run
使用Nuget或 `dotnet add package` 安装要求的组件。（项目里应该已经自带了对应版本的组件）

正确设置 `DatabaseHelper.cs` 中的连接字符串。

使用sql中的 `initDatabase.sql` 脚本初始化数据库。

使用 `dotnet run --project + 相对路径.csproj` 或对应的运行按钮编译并运行项目。