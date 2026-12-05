# Flexiobject [![License: GPL v3](https://img.shields.io/github/license/Akeloya/CustomObjectApplication.svg)](http://www.gnu.org/licenses/gpl-3.0) [![Build](https://github.com/Akeloya/CustomObjectApplication/workflows/.NET%20Core/badge.svg)](https://github.com/Akeloya/CustomObjectApplication/actions?query=workflow%3A%22.NET+Core%22) [![CodeQL](https://github.com/Akeloya/CustomObjectApplication/workflows/CodeQL/badge.svg)](https://github.com/Akeloya/CustomObjectApplication/actions?query=workflow%3ACodeQL)

Application for creating and using freely customizable configuration of data, forms, actions and other things

## Solution description

| Language | Platform      | Application GUI |
|:--------:|:-------------:|:---------------:|
|   C#     | .Net Core 11   | Avalonia app    |

## Development

- Make sure you have Visual Studio 2022 Community (or higher)
- Fork this repo
- Clone to computer
- Open solution, run build

Solution contains several projects:

- Core - this core library with definition of app API
- DbProvider - EF core database schema description and methods work with it
- AppServer - Application server for this app, all app logic implements here
- API - client side api
- AppClient - GUI application using client API

## Languages

- [English](#English)
- [Russian](#Russian)

## English

### Purpose

This project is an application of flexible customization of user-defined objects that allows the user to describe objects in the domain using fields in the window interface, add various actions on objects, create forms for editing objects without deep knowledge of programming.

### Description

- The application has a client-server architecture with its own software interface. The client can be any application that implements the processing of the project program interface (console application, service, window client).
- To work, you will need to install the application server, configure the connection to the DBMS, install and run the client.
- An application has its own data schema in the form of a set of tables that store settings and a description of the application object schema that describe the domain model of a user application for a certain domain.

To describe the subject area, the user is offered a basic set of objects:

- Folder - contains a description of the object (fields, actions, forms, object naming rules, user privileges, scripts, object display views)
- Flexiobject object - located in a folder, inherits the folder fields that describe it. Edited through the form linked to the folder.
- Custom fields - a set of fields that can be created to describe an object in a folder (number, string, list, workflow, object link, object list, text field, currency, date)
- Forms in a folder (forms for editing objects, forms for filtering the list)
- Types of displaying objects in a folder (currently only a table)

The current stage of the project is porting from the .Net Framework to .Net Core to be able to build an application for Linux.

### First run

The following example runs AppServer and AppClient locally on Windows with SQLite.
No separate database server is required. Install .NET SDK 11 and run the PowerShell
commands from the repository root.

#### 1. Restore dependencies and build

```powershell
dotnet restore src/FlexiObject.sln
dotnet build src/FlexiObject.sln --no-restore
```

#### 2. Initialize the database

Create a directory for the database file and run `init-db`:

```powershell
$dataDir = Join-Path $PWD "local-artifacts/first-run"
New-Item -ItemType Directory -Path $dataDir -Force | Out-Null
$dbPath = Join-Path $dataDir "flexi.db"
$connectionString = "Data Source=$dbPath"

dotnet run --project src/AppServer/FlexiObject.AppServer.csproj --no-launch-profile -- init-db --provider Sqlite --connection-string "$connectionString"
```

The command creates the database if it does not exist, the system schema, user and
group folders, the `Administrators` group, and its `Administrator` user.
It also supports an existing database with an empty schema.

Without `--admin-password`, the password is `Administrator`. To set a different
password, append `--admin-password "your-password"` to the initialization command.
Running initialization again on a populated database reports that the database
is not empty and leaves the password unchanged.

#### 3. Configure AppServer

`init-db` exits when finished and **does not save the connection in the server
settings**. Before starting the server, configure the same database in
`AppDbSettings.json`. In the same PowerShell window, create the settings:

```powershell
$settingsDir = Join-Path ([Environment]::GetFolderPath("CommonApplicationData")) "FlexiObject/Settings"
New-Item -ItemType Directory -Path $settingsDir -Force | Out-Null

@{
    DbType = "sqLight"
    ConnectionString = $connectionString
} | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $settingsDir "AppDbSettings.json")

@{
    HostName = "localhost"
    Port = 5555
} | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $settingsDir "ServerSettings.json")
```

On Windows, this is usually `%ProgramData%/FlexiObject/Settings`.
You need write access to this directory. If these files already exist, edit the
required settings instead of overwriting them with the examples.
`sqLight` is the string value of the existing `SQLight` database type; do not use
a numeric value for `DbType`. An absolute SQLite file path ensures that
initialization and the server use the same database regardless of their working
directories.

#### 4. Start the server and check readiness

```powershell
dotnet run --project src/AppServer/FlexiObject.AppServer.csproj --no-launch-profile -- serve
```

Leave the server running. In another PowerShell window, check its readiness:

```powershell
Invoke-RestMethod http://localhost:5555/ready
```

Wait for HTTP 200 and `IsReady = true` before signing in from the client.
Until startup completes, `/ready` returns HTTP 503.
`http://localhost:5555/ping` is also available for diagnostics.
Normal server startup applies migrations, but does not replace the initial data
setup performed by `init-db`.

#### 5. Start AppClient and sign in

In a separate terminal, run the following from the repository root:

```powershell
dotnet run --project src/AppClient/FlexiObject.AppClient.csproj --no-launch-profile
```

In the login window, open connection settings using the gear button and add a
server connection with any name, `Host = localhost`, and `Port = 5555`.
Save it and select it from the connection list. Sign in as `Administrator` using
the password set during initialization, or `Administrator` if no password was
specified.

After signing in, the main window provides Users, Groups, and Folders tabs for
creating additional users, groups, and application folders.

#### Other database engines and resetting the database

For SQL Server and PostgreSQL, use `--provider SqlServer` and
`--provider PostgreSql`, respectively, with the target database connection string.
Set the corresponding string `DbType` in the server settings to `msSqlServer` or
`postgreSql`. Examples, database creation permissions, and troubleshooting are
covered in the [AppServer documentation](src/AppServer/README.md).

To intentionally clear a populated database, use the separate `clear-db` command.
It requires confirmation and creates a backup by default. Its usage and the
`--no-backup` option are also described in the AppServer documentation.

### Object structure

```bash
Application
|--Session
   |--Folder
      |--Objects
      |--Forms
      |--Actions
      |--Fields
      |--Scrips
      |--Sub folders
```

### How can you help the project

Everyone can help the project, especially for Linux development.

## Russian

### Цель

Данный проект это приложение гибко настраеваемых объектов, позволяющее пользователю в оконном интерфейсе описать объекты предметной области с помощью полей, добавить различные действия над объектами, создать формы редактирования объектов без глубоких знаний в программировании.

### Описание

- Приложение имеет клиент-серверную архитектуру с собственным программным интерфейсом. Клиентом может являться любое приложение, реализующее обработку программного интерфейса проекта (консольное приложение, служба, оконный клиент).
- Для работы потребуется установка сервера приложений, настройки подключения к СУБД, установки и запуска клиента.
- У приложения имеется собственная схема данных в виде набора таблиц, в которых хранятся настройки и описание схемы объектов приложения, описывающих предметную модель пользовательского приложения для какой-то предметной области.

Для описания предметной области пользователю предлагается основной набор объектов:

- Папка - содержит описание объекта (поля, действия, формы, правила именования объекта, привилегии пользователей, скрипты, представления отображения объектов)
- Пользовательский объект - находится в папке, наследует поля папки, описывающие его. Редактируется через форму, привязанную к папке.
- Пользовательские поля - набор полей, которые можно создать для описания объекта в папке (число, строка, список, рабочий процесс, ссылка на объект, список объектов, текстовое поле, валюта, дата)
- Формы в папке (формы редактирования объектов, формы фильтрации списка)
- Виды отображения объектов в папке (на текущий момент только таблица)

Текущая стадия проекта - портирование с .Net Framework в .Net Core для возможности построения приложения под Linux.

### Первый запуск

Ниже приведён пример локального запуска AppServer и AppClient на Windows с SQLite.
Отдельная установка СУБД для этого варианта не требуется. Нужен .NET SDK 11;
команды PowerShell выполняются из корня репозитория.

#### 1. Восстановление зависимостей и сборка

```powershell
dotnet restore src/FlexiObject.sln
dotnet build src/FlexiObject.sln --no-restore
```

#### 2. Инициализация БД

Создайте каталог для файла БД и выполните `init-db`:

```powershell
$dataDir = Join-Path $PWD "local-artifacts/first-run"
New-Item -ItemType Directory -Path $dataDir -Force | Out-Null
$dbPath = Join-Path $dataDir "flexi.db"
$connectionString = "Data Source=$dbPath"

dotnet run --project src/AppServer/FlexiObject.AppServer.csproj --no-launch-profile -- init-db --provider Sqlite --connection-string "$connectionString"
```

Команда создаёт отсутствующую БД, системную схему, папки пользователей и групп,
группу `Administrators` и включённого в неё пользователя `Administrator`.
Она также поддерживает существующую БД с пустой схемой.

Без параметра `--admin-password` пароль пользователя — `Administrator`.
Чтобы сразу задать другой пароль, добавьте `--admin-password "ваш-пароль"`
к команде инициализации. Повторный запуск на заполненной БД завершится сообщением
«БД не пустая» и не изменит пароль.

#### 3. Настройка AppServer

`init-db` завершается после выполнения и **не сохраняет подключение в настройках
сервера**. Перед обычным запуском укажите ту же БД в `AppDbSettings.json`.
Продолжая работу в том же окне PowerShell, создайте настройки:

```powershell
$settingsDir = Join-Path ([Environment]::GetFolderPath("CommonApplicationData")) "FlexiObject/Settings"
New-Item -ItemType Directory -Path $settingsDir -Force | Out-Null

@{
    DbType = "sqLight"
    ConnectionString = $connectionString
} | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $settingsDir "AppDbSettings.json")

@{
    HostName = "localhost"
    Port = 5555
} | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $settingsDir "ServerSettings.json")
```

На Windows это обычно каталог `%ProgramData%/FlexiObject/Settings`.
Для создания и изменения файлов нужны права записи в этот каталог. Если файлы
уже существуют, отредактируйте нужные параметры вместо перезаписи примерами.
`sqLight` — строковое значение существующего типа БД `SQLight`; числовое значение
для `DbType` использовать не нужно. Абсолютный путь к SQLite-файлу позволяет
инициализации и серверу обращаться к одной БД независимо от рабочего каталога.

#### 4. Запуск сервера и проверка готовности

```powershell
dotnet run --project src/AppServer/FlexiObject.AppServer.csproj --no-launch-profile -- serve
```

Оставьте сервер работающим. В другом окне PowerShell проверьте готовность:

```powershell
Invoke-RestMethod http://localhost:5555/ready
```

Перед входом клиента дождитесь HTTP 200 и `IsReady = true`. До завершения запуска
`/ready` возвращает HTTP 503. Для диагностики доступен также
`http://localhost:5555/ping`. Обычный запуск сервера применяет миграции, но не
заменяет команду начального заполнения `init-db`.

#### 5. Запуск AppClient и первый вход

В отдельном терминале из корня репозитория выполните:

```powershell
dotnet run --project src/AppClient/FlexiObject.AppClient.csproj --no-launch-profile
```

В окне входа откройте настройки подключения кнопкой с шестерёнкой и добавьте
серверное подключение: произвольное имя, `Host = localhost`, `Port = 5555`.
Сохраните и выберите его в списке подключений. Введите логин `Administrator`
и пароль, заданный при инициализации, либо `Administrator`, если параметр пароля
не указывался.

После входа на главном экране доступны вкладки «Пользователи», «Группы» и «Папки»
для создания дополнительных пользователей, групп и папок приложения.

#### Другие СУБД и повторная подготовка

Для SQL Server и PostgreSQL используйте соответственно `--provider SqlServer`
и `--provider PostgreSql`, строку подключения к целевой БД и соответствующий
строковый `DbType` в настройках сервера: `msSqlServer` или `postgreSql`.
Примеры, требования к правам создания БД и диагностика описаны в
[документации AppServer](src/AppServer/README.md).

Для намеренной очистки заполненной БД предусмотрена отдельная команда `clear-db`
с подтверждением и резервным копированием по умолчанию. Порядок её использования
и параметр `--no-backup` также описаны в документации AppServer.

### Чем можно помочь проекту

Проекту можно помочь всем, особенно по разработке под Linux.
