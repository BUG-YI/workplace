### 环境
Windows系统：Windows10

Linux系统：Centos7



### SQLITE原生数据库

优点：免安装、配置

数据库配置文件：PFXT/Db/DbConfiguration.cs

数据库存放路径：C:\Users\user\AppData\Roaming\PFXT\Db



#### SQLITE表设计

> ProjectsM

| 字段 | 类型   | 大小 | 描述   |
|------|--------|------|--------|
| Id   | int    | -    | id     |
| Name | string | 255  | 项目名 |
| Uuid | string | 40   | uuid4  |

> TasksM

| 字段        | 类型   | 大小 | 描述       |
|-------------|--------|------|------------|
| Id          | int    | -    | id         |
| ProjectUuid | string | 40   | 项目uuid   |
| Name        | string | 255  | 任务名     |
| Count       | string | 10   | 任务数     |
| Path        | string | 20   | 运行框     |
| Args        | string | 300  | 参数       |
| Score       | string | 3    | 分数       |
| State       | int    | -    | 任务条状态 |
| Uuid        | string | 40   | uuid4      |

> ConnectionPool

| 字段     | 类型   | 大小 | 描述     |
|----------|--------|------|----------|
| Id       | int    | -    | id       |
| Uuid     | string | 40   | uuid4    |
| Name     | string | 32   | 连接名称 |
| Host     | string | 16   | IP地址   |
| Port     | int    | 6    | 端口     |
| Username | string | 120  | 用户名   |
| Passwd   | string | 120  | 密码     | 



### SSH连接

在项目中安装SSH库

```cmd
dotnet add package SSH.NET
```

